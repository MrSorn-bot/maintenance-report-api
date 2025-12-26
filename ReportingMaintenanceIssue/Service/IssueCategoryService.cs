using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto;
using ReportingMaintenanceIssue.Service.IService;

namespace ReportingMaintenanceIssue.Service
{
    public class IssueCategoryService : IIssueCategoryService
    {
        private readonly ApplicationDbContext _db;

        public IssueCategoryService(ApplicationDbContext db)
        {
            _db = db;
        }

        // CREATE
        public async Task<IssueCategoryDto> CreateAsync(IssueCategoryCreateDto dto)
        {
            var category = new IssueCategory
            {
                CategoryName = dto.CategoryName,
                DepartmentId = dto.DepartmentId
            };

            _db.IssueCategories.Add(category);
            await _db.SaveChangesAsync();

            return await GetByIdAsync(category.Id);
        }

        // GET ALL
        public async Task<List<IssueCategoryDto>> GetAllAsync()
        {
            var categories = await _db.IssueCategories
                .Include(c => c.Department)
                .ToListAsync();

            return categories.Select(MapToDto).ToList();
        }

        // GET BY ID
        public async Task<IssueCategoryDto> GetByIdAsync(int id)
        {
            var category = await _db.IssueCategories
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.Id == id);

            return category == null ? null : MapToDto(category);
        }

        // UPDATE
        public async Task<IssueCategoryDto> UpdateAsync(IssueCategoryUpdateDto dto)
        {
            var category = await _db.IssueCategories.FindAsync(dto.Id);
            if (category == null) return null;

            category.CategoryName = dto.CategoryName;
            category.DepartmentId = dto.DepartmentId;

            await _db.SaveChangesAsync();

            return await GetByIdAsync(category.Id);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _db.IssueCategories.FindAsync(id);
            if (category == null) return false;

            _db.IssueCategories.Remove(category);
            await _db.SaveChangesAsync();
            return true;
        }

        // 🔁 Mapper
        private static IssueCategoryDto MapToDto(IssueCategory c)
        {
            return new IssueCategoryDto
            {
                Id = c.Id,
                CategoryName = c.CategoryName,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.Name
            };
        }
    }
}
