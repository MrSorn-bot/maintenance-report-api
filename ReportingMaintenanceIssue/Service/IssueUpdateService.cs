using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class IssueUpdateService : IIssueUpdateService
    {
        private readonly ApplicationDbContext _db;
        private readonly IFileUpload _fileUpload;

        public IssueUpdateService(ApplicationDbContext db, IFileUpload fileUpload)
        {
            _db = db;
            _fileUpload = fileUpload;
        }

        // =====================================================
        // CREATE UPDATE (ช่างบันทึกความคืบหน้า)
        // =====================================================
        public async Task<IssueUpdateResultDto> CreateUpdateAsync(string technicianId, IssueUpdateCreateDto dto)
        {
            // 1. ตรวจสอบว่า Issue มีอยู่จริงไหม
            var issue = await _db.Issues.FindAsync(dto.IssueId);
            if (issue == null) throw new Exception("Issue not found");

            // 2. จัดการรูปภาพ (ถ้ามี)
            string? imagePath = null;
            if (dto.Image != null)
            {
                imagePath = await _fileUpload.UploadFile(dto.Image, SD.IssueImgPath); // ใช้ Path เดียวกับ Issue หรือจะแยก Folder ก็ได้
            }

            // 3. สร้างข้อมูล IssueUpdate
            var updateLog = new IssueUpdate
            {
                IssueId = dto.IssueId,
                TechnicianId = technicianId,
                Description = dto.Description,
                ImagePath = imagePath,
                UpdatedAt = DateTime.UtcNow
            };

            _db.IssueUpdates.Add(updateLog);

            // 4. (Optional) ถ้ามีการส่ง Status ใหม่มา ให้อัปเดตที่ตาราง Issue หลักด้วย
            if (!string.IsNullOrEmpty(dto.NewStatus))
            {
                issue.Status = dto.NewStatus;
                issue.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            // 5. ดึงข้อมูล User (ช่าง) เพื่อส่งกลับใน DTO
            var techUser = await _db.ApplicationUsers.FindAsync(technicianId);

            return new IssueUpdateResultDto
            {
                Id = updateLog.Id,
                IssueId = updateLog.IssueId,
                TechnicianName = techUser?.UserName ?? "Unknown",
                Description = updateLog.Description,
                ImagePath = updateLog.ImagePath,
                UpdatedAt = updateLog.UpdatedAt
            };
        }

        // =====================================================
        // GET HISTORY (ดูประวัติการอัปเดตของงานนั้นๆ)
        // =====================================================
        public async Task<List<IssueUpdateResultDto>> GetHistoryByIssueIdAsync(int issueId)
        {
            return await _db.IssueUpdates
                .Where(u => u.IssueId == issueId)
                .Include(u => u.Technician)
                .OrderByDescending(u => u.UpdatedAt) // เรียงจากล่าสุดไปเก่า
                .Select(u => new IssueUpdateResultDto
                {
                    Id = u.Id,
                    IssueId = u.IssueId,
                    TechnicianName = u.Technician.UserName, // หรือ .FirstName + .LastName
                    Description = u.Description,
                    ImagePath = u.ImagePath,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync();
        }
        // ... (code เดิม)

        // =====================================================
        // EDIT UPDATE (แก้ไขข้อความ/รูปภาพ)
        // =====================================================
        public async Task<IssueUpdateResultDto> EditUpdateAsync(int id, string userId, IssueUpdateEditDto dto)
        {
            var updateLog = await _db.IssueUpdates.FindAsync(id);
            if (updateLog == null) throw new Exception("Update log not found");

            // 🔒 Security Check: ต้องเป็นเจ้าของโพสต์เท่านั้นถึงแก้ได้
            if (updateLog.TechnicianId != userId)
                throw new Exception("You are not authorized to edit this update.");

            // อัปเดตข้อความ
            updateLog.Description = dto.Description;
            updateLog.UpdatedAt = DateTime.UtcNow;

            // อัปเดตรูปภาพ (ถ้ามีการส่งรูปใหม่มา)
            if (dto.NewImage != null)
            {
                // 1. ลบรูปเก่าทิ้งก่อน (ถ้ามี)
                if (!string.IsNullOrEmpty(updateLog.ImagePath))
                {
                    _fileUpload.DeleteFile(updateLog.ImagePath);
                }

                // 2. อัปโหลดรูปใหม่
                updateLog.ImagePath = await _fileUpload.UploadFile(dto.NewImage, SD.IssueImgPath);
            }

            _db.IssueUpdates.Update(updateLog);
            await _db.SaveChangesAsync();

            // Return DTO กลับไป
            var techUser = await _db.ApplicationUsers.FindAsync(userId);
            return new IssueUpdateResultDto
            {
                Id = updateLog.Id,
                IssueId = updateLog.IssueId,
                TechnicianName = techUser?.UserName ?? "Unknown",
                Description = updateLog.Description,
                ImagePath = updateLog.ImagePath,
                UpdatedAt = updateLog.UpdatedAt
            };
        }

        // =====================================================
        // DELETE UPDATE (ลบรายการอัปเดต)
        // =====================================================
        public async Task<bool> DeleteUpdateAsync(int id, string userId)
        {
            var updateLog = await _db.IssueUpdates.FindAsync(id);
            if (updateLog == null) return false;

            // 🔒 Security Check: ต้องเป็นเจ้าของโพสต์ หรือเป็น Admin ถึงจะลบได้
            // (ในที่นี้เช็คแค่เจ้าของก่อน ถ้าอยากให้ Admin ลบได้ต้องส่ง Role มาเช็คเพิ่ม)
            if (updateLog.TechnicianId != userId)
                throw new Exception("You are not authorized to delete this update.");

            // 1. ลบรูปภาพออกจาก Server
            if (!string.IsNullOrEmpty(updateLog.ImagePath))
            {
                _fileUpload.DeleteFile(updateLog.ImagePath);
            }

            // 2. ลบข้อมูลจาก Database
            _db.IssueUpdates.Remove(updateLog);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}