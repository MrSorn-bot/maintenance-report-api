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

        public IssueService(ApplicationDbContext db, IFileUpload fileUpload)
        {
            _db = db;
            _fileUpload = fileUpload;
        }

        // =====================================================
        // 1. CREATE (USER)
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
        // 2. GET ALL (ADMIN)
        // =====================================================
        public async Task<List<IssueListDto>> GetAllAsync()
        {
            return await _db.Issues
                .Include(i => i.Category)
                .Include(i => i.Location)
                .Include(i => i.AssignedTo)
                    .ThenInclude(u => u.TechnicianProfile)
                        .ThenInclude(tp => tp.Department)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => MapToListDto(i))
                .ToListAsync();
        }

        // =====================================================
        // 3. GET MY ISSUES (USER)
        // =====================================================
        public async Task<List<IssueListDto>> GetMyIssuesAsync(string userId)
        {
            return await _db.Issues
                .Where(i => i.UserId == userId)
                .Include(i => i.Category)
                .Include(i => i.Location)
                .Include(i => i.AssignedTo)
                    .ThenInclude(u => u.TechnicianProfile)
                        .ThenInclude(tp => tp.Department)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => MapToListDto(i))
                .ToListAsync();
        }

        // =====================================================
        // 4. GET BY ID (DETAIL)
        // =====================================================
        public async Task<IssueDto?> GetByIdAsync(int id)
        {
            var issue = await _db.Issues
                .Include(i => i.User)
                .Include(i => i.Category)
                .Include(i => i.Location)
                .Include(i => i.AssignedTo)
                    .ThenInclude(u => u.TechnicianProfile)
                        .ThenInclude(tp => tp.Department)
                .FirstOrDefaultAsync(i => i.Id == id);

            return issue == null ? null : MapToDto(issue);
        }

        // =====================================================
        // 5. USER UPDATE
        // =====================================================
        public async Task<IssueDto?> UserUpdateAsync(string userId, IssueUserUpdateDto dto)
        {
            var issue = await _db.Issues.FindAsync(dto.Id);
            if (issue == null || issue.UserId != userId) return null;

            issue.Title = dto.Title;
            issue.Description = dto.Description;
            issue.CategoryId = dto.CategoryId;
            issue.LocationId = dto.LocationId;
            issue.Latitude = dto.Latitude;
            issue.Longitude = dto.Longitude;
            issue.UpdatedAt = DateTime.UtcNow;

            if (dto.Image != null)
            {
                if (!string.IsNullOrWhiteSpace(issue.ImagePath))
                    _fileUpload.DeleteFile(issue.ImagePath);
                issue.ImagePath = await _fileUpload.UploadFile(dto.Image, SD.IssueImgPath);
            }

            await _db.SaveChangesAsync();
            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // 6. UPDATE STATUS (ADMIN/TECH) - [FIXED]
        // =====================================================
        public async Task<IssueDto?> UpdateStatusAsync(IssueUpdateStatusDto dto)
        {
            var issue = await _db.Issues.FindAsync(dto.Id);
            if (issue == null) return null;

            // ตรวจสอบว่า Status ที่ส่งมามีอยู่ในระบบหรือไม่
            if (!SD.IssueStatuses.Contains(dto.Status)) throw new Exception("Invalid issue status.");

            // ตรวจสอบ Flow การเปลี่ยนสถานะ
            if (!CanChangeStatus(issue.Status, dto.Status)) throw new Exception($"ไม่สามารถเปลี่ยนสถานะจาก {issue.Status} เป็น {dto.Status} ได้");

            issue.Status = dto.Status;

            // กรณีเปลี่ยนกลับเป็น Pending (ยกเลิกการมอบหมาย)
            if (dto.Status == SD.Status_Pending)
            {
                issue.AssignedToId = null; // เคลียร์ชื่อช่าง
            }
            // กรณีอื่นๆ ถ้ามีการส่ง AssignedToId มาให้อัปเดตด้วย
            else if (!string.IsNullOrEmpty(dto.AssignedToId))
            {
                issue.AssignedToId = dto.AssignedToId;
            }

            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // 7. ASSIGN ISSUE (ADMIN) - [FIXED]
        // =====================================================
        public async Task<bool> AssignIssueAsync(IssueAssignDto dto)
        {
            var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == dto.IssueId);
            if (issue == null) throw new Exception("ไม่พบใบงานที่ระบุ");

            // 1. เช็คว่างานจบไปแล้วหรือยัง?
            if (issue.Status == SD.Status_Completed || issue.Status == SD.Status_Cancelled || issue.Status == SD.Status_Rejected)
            {
                throw new Exception($"ไม่สามารถมอบหมายงานได้ เนื่องจากงานอยู่ในสถานะ {issue.Status}");
            }

            // 2. เช็คว่าช่างมีตัวตนจริงไหม?
            var technicianExists = await _db.ApplicationUsers.AnyAsync(u => u.Id == dto.AssignedToId);
            if (!technicianExists) throw new Exception("ไม่พบข้อมูลช่าง (User ID ไม่ถูกต้อง)");

            // 3. อัปเดตข้อมูล
            issue.AssignedToId = dto.AssignedToId;

            // เปลี่ยนสถานะเป็น Assigned ทันที ถ้าสถานะเดิมคือ Pending หรือ Assigned
            if (issue.Status == SD.Status_Pending || issue.Status == SD.Status_Assigned)
            {
                issue.Status = SD.Status_Assigned;
            }

            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================
        // 8. DELETE
        // =====================================================
        public async Task<bool> DeleteAsync(int id)
        {
            var issue = await _db.Issues.FindAsync(id);
            if (issue == null) return false;

            if (!string.IsNullOrEmpty(issue.ImagePath)) _fileUpload.DeleteFile(issue.ImagePath);
            _db.Issues.Remove(issue);
            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================
        // 9. CANCEL
        // =====================================================
        public async Task<bool> CancelAsync(int id, string userId)
        {
            var issue = await _db.Issues.FindAsync(id);
            if (issue == null) return false;
            if (issue.UserId != userId) return false;

            issue.Status = SD.Status_Cancelled;
            issue.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================
        // MAPPERS
        // =====================================================
        private static IssueListDto MapToListDto(Issue i)
        {
            return new IssueListDto
            {
                Id = i.Id,
                Title = i.Title,
                Status = i.Status,
                CategoryName = i.Category?.CategoryName ?? "N/A",
                LocationName = i.Location?.Name ?? "N/A",
                CreatedAt = i.CreatedAt,
                AssignedToName = i.AssignedTo?.UserName, // ใช้ ? ป้องกัน Null
                AssignedToId = i.AssignedToId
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
                UserName = i.User?.UserName ?? "Unknown",
                CategoryId = i.CategoryId,
                CategoryName = i.Category?.CategoryName,
                LocationId = i.LocationId,
                LocationName = i.Location?.Name,
                Latitude = i.Latitude,
                Longitude = i.Longitude,

                AssignedToId = i.AssignedToId,
                AssignedToName = i.AssignedTo?.UserName,
                AssignedToDepartment = i.AssignedTo?.TechnicianProfile?.Department?.Name,
                AssignedToExpertise = i.AssignedTo?.TechnicianProfile?.Expertise,

                ImagePath = i.ImagePath,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            };
        }

        // =====================================================
        // STATUS FLOW CONTROL
        // =====================================================
        private static bool CanChangeStatus(string current, string next)
        {
            if (current == next) return true;

            return current switch
            {
                SD.Status_Pending => next == SD.Status_Assigned || next == SD.Status_Rejected || next == SD.Status_Cancelled,
                SD.Status_Assigned => next == SD.Status_InProgress || next == SD.Status_Pending || next == SD.Status_Cancelled,
                SD.Status_InProgress => next == SD.Status_Completed || next == SD.Status_Assigned || next == SD.Status_Cancelled,
                SD.Status_Completed => false,
                SD.Status_Rejected => false,
                SD.Status_Cancelled => false,
                _ => false
            };
        }
    }
}