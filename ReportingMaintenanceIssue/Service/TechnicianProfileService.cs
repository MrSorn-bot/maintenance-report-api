using Microsoft.AspNetCore.Identity;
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
        private readonly UserManager<ApplicationUser> _userManager;

        // ✅ 1. เพิ่ม RoleManager
        private readonly RoleManager<IdentityRole> _roleManager;

        public TechnicianProfileService(
            ApplicationDbContext db,
            IFileUpload fileUpload,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager) // ✅ 2. Inject เข้ามา
        {
            _db = db;
            _fileUpload = fileUpload;
            _userManager = userManager;
            _roleManager = roleManager; // ✅ 3. Assign ค่า
        }


        // ===============================
        // CREATE
        // ===============================
        public async Task<TechnicianProfile> CreateAsync(TechnicianCreateDto dto)
        {
            // เช็คว่ามี Profile ซ้ำไหม
            if (await _db.TechnicianProfiles.AnyAsync(t => t.UserId == dto.UserId))
                throw new Exception("Technician profile already exists.");

            // เช็คว่ามี User จริงไหม
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                throw new Exception("User not found");

            // อัปโหลดรูปภาพ
            string? imagePath = null;
            if (dto.Image != null)
                imagePath = await _fileUpload.UploadFile(
                    dto.Image,
                    SD.TProfileImgPath
                );

            // แปลง DTO เป็น Entity
            var profile = ToEntity(dto, imagePath);

            _db.TechnicianProfiles.Add(profile);

            // =========================================================
            // 🔥🔥🔥 [จุดที่แก้ Error] จัดการ Role Engineer 🔥🔥🔥
            // =========================================================

            // 1. เช็คว่ามี Role นี้ใน Database หรือยัง? ถ้าไม่มีให้สร้างใหม่
            if (!await _roleManager.RoleExistsAsync(SD.Role_Engineer))
            {
                await _roleManager.CreateAsync(new IdentityRole(SD.Role_Engineer));
            }

            // 2. เช็คว่า User คนนี้มี Role หรือยัง ถ้ายังให้เพิ่มเข้าไป
            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Contains(SD.Role_Engineer))
            {
                // ถ้าต้องการลบ Role เก่าออกให้เปิด Comment บรรทัดล่างนี้
                // await _userManager.RemoveFromRolesAsync(user, roles); 

                await _userManager.AddToRoleAsync(user, SD.Role_Engineer);
            }
            // =========================================================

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
                // ลบรูปเก่าถ้ามี
                if (!string.IsNullOrWhiteSpace(existing.ImagePath))
                {
                    _fileUpload.DeleteFile(existing.ImagePath);
                }

                // อัปโหลดรูปใหม่
                newImagePath = await _fileUpload.UploadFile(
                    dto.Image,
                    SD.TProfileImgPath
                );
            }

            // Map ข้อมูลใหม่ลงไป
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

            // ลบรูปก่อน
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
                .Include(t => t.Department)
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
                    CurrentStatus = t.CurrentStatus,

                    DepartmentId = t.DepartmentId,
                    DepartmentName = t.Department != null ? t.Department.Name : "-"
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
                .Include(t => t.Department)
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
                    CurrentStatus = t.CurrentStatus,

                    DepartmentId = t.DepartmentId,
                    DepartmentName = t.Department != null ? t.Department.Name : "-"
                })
                .OrderBy(t => t.FirstName)
                .ToListAsync();
        }

        // ===============================
        // HELPER: ToEntity
        // ===============================
        public static TechnicianProfile ToEntity(TechnicianCreateDto dto, string? imagePath)
        {
            return new TechnicianProfile
            {
                UserId = dto.UserId,
                Position = dto.Position,
                Expertise = dto.Expertise,
                HireDate = dto.HireDate,
                Shift = dto.Shift,
                ImagePath = imagePath,
                CurrentStatus = SD.TechStatus_OffDuty,
                DepartmentId = dto.DepartmentId
            };
        }

        // ===============================
        // HELPER: MapUpdate
        // ===============================
        public static void MapUpdate(TechnicianUpdateDto dto, TechnicianProfile entity, string? imagePath)
        {
            entity.Position = dto.Position;
            entity.Expertise = dto.Expertise;
            entity.HireDate = dto.HireDate;
            entity.Shift = dto.Shift;
            entity.CurrentStatus = dto.CurrentStatus;
            entity.DepartmentId = dto.DepartmentId;

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                entity.ImagePath = imagePath;
            }
        }

    }
}