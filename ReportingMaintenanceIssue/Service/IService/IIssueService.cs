using ReportingMaintenanceIssue.Models.Dtos.IssueDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IIssueService
    {
        Task<IssueDto> CreateAsync(string userId, IssueCreateDto dto);

        Task<List<IssueListDto>> GetAllAsync();
        Task<List<IssueListDto>> GetMyIssuesAsync(string userId);
        Task<IssueDto?> GetByIdAsync(int id);

        Task<IssueDto?> UserUpdateAsync(string userId, IssueUserUpdateDto dto);

        Task<IssueDto?> UpdateStatusAsync(IssueUpdateStatusDto dto);
    }
}
