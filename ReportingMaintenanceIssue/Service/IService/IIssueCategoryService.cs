using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IIssueCategoryService
    {
        Task<IssueCategoryDto> CreateAsync(IssueCategoryCreateDto dto);
        Task<IssueCategoryDto> UpdateAsync(IssueCategoryUpdateDto dto);
        Task<bool> DeleteAsync(int id);

        Task<List<IssueCategoryDto>> GetAllAsync();
        Task<IssueCategoryDto> GetByIdAsync(int id);
    }
}
