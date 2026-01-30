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

        Task<bool> DeleteAsync(int id);

        Task<IssueDto?> UpdateStatusAsync(IssueUpdateStatusDto dto);

        // =========================================================
        // ✅ เพิ่ม 2 Method นี้ครับ
        // =========================================================

        // 1. สำหรับ Admin มอบหมายงานให้ช่าง
        Task<bool> AssignIssueAsync(IssueAssignDto dto);

        // 2. สำหรับ User กดยกเลิกงาน (Soft Delete / Change Status)
        Task<bool> CancelAsync(int id, string userId);
    }
}