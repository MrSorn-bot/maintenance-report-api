using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.TechnicianDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class TechnicianProfileService : ITechnicianProfileService
    {
        private readonly ApplicationDbContext _db;
        private readonly IFileUpload _fileUpload;

        public TechnicianProfileService(
            ApplicationDbContext db,
            IFileUpload fileUpload)
        {
            _db = db;
            _fileUpload = fileUpload;
        }

        // ===============================
        // CREATE
        // ===============================
        public async Task<TechnicianProfile> CreateAsync(TechnicianCreateDto dto)
        {
            if (await _db.TechnicianProfiles.AnyAsync(t => t.UserId == dto.UserId))
                throw new Exception("Technician profile already exists.");

            string? imagePath = null;

            if (dto.Image != null)
                imagePath = await _fileUpload.UploadFile(
    dto.Image,
    SD.TProfileImgPath   // ✅ ตรงนี้แหละ
);

            var profile = ToEntity(dto, imagePath);

            _db.TechnicianProfiles.Add(profile);
            await _db.SaveChangesAsync();

            return profile;
        }

        // ===============================
        // UPDATE
        // ===============================
        public async Task<TechnicianProfile?> UpdateAsync(TechnicianUpdateDto dto)
        {
            var existing = await _db.TechnicianProfiles
                .FirstOrDefaultAsync(t => t.UserId == dto.UserId);

            if (existing == null) return null;

            string? newImagePath = null;

            if (dto.Image != null)
            {
                // 🔥 ลบรูปเก่าถ้ามี
                if (!string.IsNullOrWhiteSpace(existing.ImagePath))
                {
                    _fileUpload.DeleteFile(existing.ImagePath);
                }

                // 🔥 อัปโหลดรูปใหม่เข้าโฟลเดอร์ TechnicianProfile
                newImagePath = await _fileUpload.UploadFile(
                    dto.Image,
                    SD.TProfileImgPath
                );
            }


            MapUpdate(dto, existing, newImagePath);

            await _db.SaveChangesAsync();
            return existing;
        }

        // ===============================
        // DELETE
        // ===============================
        public async Task<bool> DeleteAsync(string userId)
        {
            var profile = await _db.TechnicianProfiles
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (profile == null)
                return false;

            // 🔥 ลบรูปก่อน
            if (!string.IsNullOrWhiteSpace(profile.ImagePath))
            {
                _fileUpload.DeleteFile(profile.ImagePath);
            }

            _db.TechnicianProfiles.Remove(profile);
            await _db.SaveChangesAsync();

            return true;
        }


        // ===============================
        // GET BY ID
        // ===============================
        public async Task<TechnicianDto?> GetByIdAsync(string userId)
        {
            return await _db.TechnicianProfiles
                .Include(t => t.User)
                .Where(t => t.UserId == userId)
                .Select(t => new TechnicianDto
                {
                    UserId = t.UserId,
                    FirstName = t.User.FirstName,
                    LastName = t.User.LastName,
                    Email = t.User.Email,
                    Position = t.Position,
                    Expertise = t.Expertise,
                    HireDate = t.HireDate,
                    Shift = t.Shift,
                    ImagePath = t.ImagePath,
                    CurrentStatus = t.CurrentStatus
                })
                .FirstOrDefaultAsync();
        }

        // ===============================
        // GET ALL
        // ===============================
        public async Task<List<TechnicianDto>> GetAllAsync()
        {
            return await _db.TechnicianProfiles
                .Include(t => t.User)
                .Select(t => new TechnicianDto
                {
                    UserId = t.UserId,
                    FirstName = t.User.FirstName,
                    LastName = t.User.LastName,
                    Email = t.User.Email,
                    Position = t.Position,
                    Expertise = t.Expertise,
                    HireDate = t.HireDate,
                    Shift = t.Shift,
                    ImagePath = t.ImagePath,
                    CurrentStatus = t.CurrentStatus
                })
                .OrderBy(t => t.FirstName)
                .ToListAsync();
        }

        public static TechnicianProfile ToEntity(TechnicianCreateDto dto,string? imagePath)
        {
            return new TechnicianProfile
            {
                UserId = dto.UserId,
                Position = dto.Position,
                Expertise = dto.Expertise,
                HireDate = dto.HireDate,
                Shift = dto.Shift,
                ImagePath = imagePath,
                CurrentStatus = SD.TechStatus_OffDuty
            };
        }

        public static void MapUpdate(TechnicianUpdateDto dto,TechnicianProfile entity,string? imagePath)
        {
            entity.Position = dto.Position;
            entity.Expertise = dto.Expertise;
            entity.HireDate = dto.HireDate;
            entity.Shift = dto.Shift;
            entity.CurrentStatus = dto.CurrentStatus;

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                entity.ImagePath = imagePath;
            }

        }
    }
}
