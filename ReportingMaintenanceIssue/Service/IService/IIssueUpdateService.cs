using ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IIssueUpdateService
    {
        Task<IssueUpdateResultDto> CreateUpdateAsync(string technicianId, IssueUpdateCreateDto dto);
        Task<List<IssueUpdateResultDto>> GetHistoryByIssueIdAsync(int issueId);

        // ✅ เพิ่ม 2 บรรทัดนี้
        Task<IssueUpdateResultDto> EditUpdateAsync(int id, string userId, IssueUpdateEditDto dto);
        Task<bool> DeleteUpdateAsync(int id, string userId);
    }
}