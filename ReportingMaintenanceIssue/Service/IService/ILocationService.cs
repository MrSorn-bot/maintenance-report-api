using ReportingMaintenanceIssue.Models.Dtos.LocationDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetAllAsync();
        Task<LocationDto?> GetByIdAsync(int id);
        Task<LocationDto> CreateAsync(LocationCreateDto dto);
        Task<LocationDto?> UpdateAsync(LocationUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
