using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.TechnicianDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface ITechnicianProfileService
    {
        Task<TechnicianProfile> CreateAsync(TechnicianCreateDto dto);
        Task<TechnicianProfile?> UpdateAsync(TechnicianUpdateDto dto);
        Task<bool> DeleteAsync(string userId);
        Task<List<TechnicianDto>> GetAllAsync();
        Task<TechnicianDto?> GetByIdAsync(string userId);
    }
}
