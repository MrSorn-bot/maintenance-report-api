using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.IssueDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class IssueService : IIssueService
    {
        private readonly ApplicationDbContext _db;
        private readonly IFileUpload _fileUpload;

        public IssueService(
            ApplicationDbContext db,
            IFileUpload fileUpload)
        {
            _db = db;
            _fileUpload = fileUpload;
        }

        // =====================================================
        // CREATE (USER)
        // =====================================================
        public async Task<IssueDto> CreateAsync(string userId, IssueCreateDto dto)
        {
            string? imagePath = null;

            if (dto.Image != null)
                imagePath = await _fileUpload.UploadFile(dto.Image, SD.IssueImgPath);

            var issue = new Issue
            {
                UserId = userId,
                CategoryId = dto.CategoryId,
                LocationId = dto.LocationId,
                Title = dto.Title,
                Description = dto.Description,
                ImagePath = imagePath,

                // ✅✅ เพิ่มพิกัด (Latitude, Longitude)
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,

                Status = SD.Status_Pending,
                CreatedAt = DateTime.UtcNow
            };

            _db.Issues.Add(issue);
            await _db.SaveChangesAsync();

            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // GET ALL (ADMIN)
        // =====================================================
        public async Task<List<IssueListDto>> GetAllAsync()
        {
            return await _db.Issues
                .Include(i => i.Category)
                .Include(i => i.Location)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => MapToListDto(i))
                .ToListAsync();
        }

        // =====================================================
        // GET MY ISSUES (USER)
        // =====================================================
        public async Task<List<IssueListDto>> GetMyIssuesAsync(string userId)
        {
            return await _db.Issues
                .Where(i => i.UserId == userId)
                .Include(i => i.Category)
                .Include(i => i.Location)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => MapToListDto(i))
                .ToListAsync();
        }

        // =====================================================
        // GET DETAIL
        // =====================================================
        public async Task<IssueDto?> GetByIdAsync(int id)
        {
            var issue = await _db.Issues
                .Include(i => i.User)
                .Include(i => i.Category)
                .Include(i => i.Location)
                .Include(i => i.AssignedTo)
                .FirstOrDefaultAsync(i => i.Id == id);

            return issue == null ? null : MapToDto(issue);
        }

        // =====================================================
        // USER UPDATE (แก้เฉพาะของตัวเอง)
        // =====================================================
        public async Task<IssueDto?> UserUpdateAsync(string userId, IssueUserUpdateDto dto)
        {
            var issue = await _db.Issues.FindAsync(dto.Id);
            if (issue == null || issue.UserId != userId)
                return null;

            issue.Title = dto.Title;
            issue.Description = dto.Description;
            issue.CategoryId = dto.CategoryId;
            issue.LocationId = dto.LocationId;

            // ✅✅ อัปเดตพิกัดด้วย (ถ้ามีการแก้ไข)
            issue.Latitude = dto.Latitude;
            issue.Longitude = dto.Longitude;

            issue.UpdatedAt = DateTime.UtcNow;

            if (dto.Image != null)
            {
                if (!string.IsNullOrWhiteSpace(issue.ImagePath))
                    _fileUpload.DeleteFile(issue.ImagePath);

                issue.ImagePath = await _fileUpload.UploadFile(
                    dto.Image,
                    SD.IssueImgPath
                );
            }

            await _db.SaveChangesAsync();
            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // ADMIN / TECH UPDATE STATUS
        // =====================================================
        public async Task<IssueDto?> UpdateStatusAsync(IssueUpdateStatusDto dto)
        {
            var issue = await _db.Issues.FindAsync(dto.Id);
            if (issue == null) return null;

            // Validate status
            if (!SD.IssueStatuses.Contains(dto.Status))
                throw new Exception("Invalid issue status.");

            // Validate transition
            if (!CanChangeStatus(issue.Status, dto.Status))
                throw new Exception("Invalid status transition.");

            issue.Status = dto.Status;

            // ถ้ามีการส่ง AssignedToId มาด้วยให้อัปเดต (กรณีเปลี่ยนคน หรือเปลี่ยนสถานะกลับ)
            if (!string.IsNullOrEmpty(dto.AssignedToId))
            {
                issue.AssignedToId = dto.AssignedToId;
            }

            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // ✅ ADMIN: ASSIGN ISSUE (มอบหมายงาน)
        // =====================================================
        public async Task<bool> AssignIssueAsync(IssueAssignDto dto)
        {
            var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == dto.IssueId);
            if (issue == null) return false;

            // อัปเดต ID ช่าง
            issue.AssignedToId = dto.AssignedToId;

            // เปลี่ยนสถานะเป็น Assigned
            issue.Status = SD.Status_Assigned;

            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================
        // ✅ DELETE (ลบจริง - Hard Delete)
        // =====================================================
        public async Task<bool> DeleteAsync(int id)
        {
            var issue = await _db.Issues.FindAsync(id);
            if (issue == null) return false;

            // ลบรูปภาพออกจาก Server (ถ้ามี)
            if (!string.IsNullOrEmpty(issue.ImagePath))
            {
                _fileUpload.DeleteFile(issue.ImagePath);
            }

            _db.Issues.Remove(issue);
            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================
        // ✅ CANCEL (ยกเลิก - Soft Delete / Change Status)
        // =====================================================
        public async Task<bool> CancelAsync(int id, string userId)
        {
            var issue = await _db.Issues.FindAsync(id);
            if (issue == null) return false;

            // ตรวจสอบสิทธิ์ (ต้องเป็นเจ้าของ)
            if (issue.UserId != userId) return false;

            issue.Status = SD.Status_Cancelled;
            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================
        // 🔁 MAPPERS
        // =====================================================
        private static IssueListDto MapToListDto(Issue i)
        {
            return new IssueListDto
            {
                Id = i.Id,
                Title = i.Title,
                Status = i.Status,
                CategoryName = i.Category.CategoryName,
                LocationName = i.Location.Name,
                CreatedAt = i.CreatedAt
                // (ปกติหน้า List อาจจะไม่ต้องโชว์ Lat/Long แต่ถ้าจะโชว์ก็เพิ่มได้ครับ)
            };
        }

        private static IssueDto MapToDto(Issue i)
        {
            return new IssueDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Status = i.Status,
                UserId = i.UserId,
                UserName = i.User.UserName,
                CategoryId = i.CategoryId,
                CategoryName = i.Category.CategoryName,
                LocationId = i.LocationId,
                LocationName = i.Location.Name,

                // ✅✅ เพิ่ม Map ค่าพิกัดส่งกลับไปให้ Frontend
                Latitude = i.Latitude,
                Longitude = i.Longitude,

                AssignedToId = i.AssignedToId,
                AssignedToName = i.AssignedTo != null
                    ? i.AssignedTo.UserName
                    : null,
                ImagePath = i.ImagePath,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            };
        }

        // =====================================================
        // 🔒 STATUS FLOW CONTROL
        // =====================================================
        private static bool CanChangeStatus(string current, string next)
        {
            // ถ้าสถานะเดิมกับสถานะใหม่เหมือนกัน อนุญาตให้ผ่าน (เผื่อ update field อื่น)
            if (current == next) return true;

            return current switch
            {
                SD.Status_Pending =>
                    next == SD.Status_Assigned ||
                    next == SD.Status_Rejected ||
                    next == SD.Status_Cancelled, // อนุญาตให้ User Cancel ได้ตอน Pending

                SD.Status_Assigned =>
                    next == SD.Status_InProgress ||
                    next == SD.Status_Pending, // เผื่อ Unassign

                SD.Status_InProgress =>
                    next == SD.Status_Completed ||
                    next == SD.Status_Cancelled ||
                    next == SD.Status_Assigned, // เผื่อส่งกลับไป Assign ใหม่

                _ => false
            };
        }
    }
}