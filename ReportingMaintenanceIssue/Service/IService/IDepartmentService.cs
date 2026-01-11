using ReportingMaintenanceIssue.Models.Dtos.DepartmentDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDTO>> GetAllAsync();
        Task<List<DepartmentDTO>> GetAllActiveAsync();
        Task<DepartmentDTO?> GetByIdAsync(int id);
        Task<DepartmentDTO> CreateAsync(DepartmentCreateDTO dto);
        Task<DepartmentDTO?> UpdateAsync(DepartmentUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}