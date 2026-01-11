using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.DepartmentDto;
using ReportingMaintenanceIssue.Service.IService;

namespace ReportingMaintenanceIssue.Service
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _db;

        public DepartmentService(ApplicationDbContext db)
        {
            _db = db;
        }

        // CREATE
        public async Task<DepartmentDTO> CreateAsync(DepartmentCreateDTO dto)
        {
            var department = new Department
            {
                Name = dto.Name,
                ContactInfo = dto.ContactInfo,
                IsActive = true
            };

            _db.Departments.Add(department);
            await _db.SaveChangesAsync();

            return MapToDTO(department);
        }

        // GET ALL
        public async Task<List<DepartmentDTO>> GetAllAsync()
        {
            return await _db.Departments
                .AsNoTracking()
                .Select(d => MapToDTO(d))
                .ToListAsync();
        }

        public async Task<List<DepartmentDTO>> GetAllActiveAsync()
        {
            return await _db.Departments
                .Where(d => d.IsActive)
                .AsNoTracking()
                .Select(d => MapToDTO(d))
                .ToListAsync();
        }
        // GET BY ID
        public async Task<DepartmentDTO?> GetByIdAsync(int id)
        {
            var department = await _db.Departments.FindAsync(id);
            return department == null ? null : MapToDTO(department);
        }

        // UPDATE
        public async Task<DepartmentDTO?> UpdateAsync(DepartmentUpdateDTO dto)
        {
            var existing = await _db.Departments.FindAsync(dto.Id);
            if (existing == null) return null;

            existing.Name = dto.Name;
            existing.ContactInfo = dto.ContactInfo;
            existing.IsActive = dto.IsActive;

            await _db.SaveChangesAsync();
            return MapToDTO(existing);
        }

        // DELETE (Soft Delete)
        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _db.Departments.FindAsync(id);
            if (department == null) return false;

            department.IsActive = false;
            await _db.SaveChangesAsync();

            return true;
        }

        // 🔁 Mapper (ช่วยให้โค้ดสะอาด)
        private static DepartmentDTO MapToDTO(Department d)
        {
            return new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                ContactInfo = d.ContactInfo,
                IsActive = d.IsActive
            };
        }

    }
}
