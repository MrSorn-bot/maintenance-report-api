using ReportingMaintenanceIssue.Models.Dtos.RatingDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IRatingService
    {
        Task<RatingResultDto> CreateRatingAsync(string userId, RatingCreateDto dto);
        Task<List<RatingResultDto>> GetRatingsByIssueIdAsync(int issueId);
        Task<RatingResultDto> EditRatingAsync(string userId, RatingEditDto dto);
        Task<bool> DeleteRatingAsync(int id, string userId, bool isAdmin);

        // ✅ ปรับปรุงให้รับ startDate และ endDate
        Task<object> GetRatingSummaryAsync(DateTime? startDate, DateTime? endDate);
    }
}