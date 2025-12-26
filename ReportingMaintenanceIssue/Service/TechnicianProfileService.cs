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
                imagePath = await _fileUpload.UploadFile(dto.Image);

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
                if (!string.IsNullOrEmpty(existing.ImagePath))
                    _fileUpload.DeleteFile(existing.ImagePath);

                newImagePath = await _fileUpload.UploadFile(dto.Image);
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
            var profile = await _db.TechnicianProfiles.FindAsync(userId);
            if (profile == null) return false;

            if (!string.IsNullOrEmpty(profile.ImagePath))
                _fileUpload.DeleteFile(profile.ImagePath);

            _db.TechnicianProfiles.Remove(profile);
            await _db.SaveChangesAsync();
            return true;
        }

        // ===============================
        // GET BY ID
        // ===============================
        public async Task<TechnicianProfile?> GetByIdAsync(string userId)
        {
            return await _db.TechnicianProfiles
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.UserId == userId);
        }

        // ===============================
        // GET ALL
        // ===============================
        public async Task<List<TechnicianProfile>> GetAllAsync()
        {
            return await _db.TechnicianProfiles
                .Include(t => t.User)
                .OrderBy(t => t.User.UserName)
                .ToListAsync();
        }

        public static TechnicianProfile ToEntity(
           TechnicianCreateDto dto,
           string? imagePath)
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

        public static void MapUpdate(
            TechnicianUpdateDto dto,
            TechnicianProfile entity,
            string? imagePath)
        {
            entity.Position = dto.Position;
            entity.Expertise = dto.Expertise;
            entity.HireDate = dto.HireDate;
            entity.Shift = dto.Shift;
            entity.CurrentStatus = dto.CurrentStatus;

            if (imagePath != null)
                entity.ImagePath = imagePath;
        }
    }
}
