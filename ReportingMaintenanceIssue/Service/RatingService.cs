using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.RatingDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility; // เพื่อใช้ SD.Status_Completed

namespace ReportingMaintenanceIssue.Service
{
    public class RatingService : IRatingService
    {
        private readonly ApplicationDbContext _db;

        public RatingService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<RatingResultDto> CreateRatingAsync(string userId, RatingCreateDto dto)
        {
            // 1. ตรวจสอบว่ามีงานนี้อยู่จริงไหม
            var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == dto.IssueId);
            if (issue == null)
                throw new Exception("Issue not found");

            // 2. (สำคัญ) ต้องเป็นงานที่ "Completed" แล้วเท่านั้นถึงจะให้คะแนนได้
            if (issue.Status != SD.Status_Completed)
                throw new Exception("You can only rate completed issues.");

            // 3. ตรวจสอบว่าเป็นเจ้าของงานหรือไม่ (คนแจ้งเท่านั้นที่มีสิทธิ์ให้คะแนน)
            if (issue.UserId != userId)
                throw new Exception("You are not authorized to rate this issue.");

            // 4. ตรวจสอบว่าเคยให้คะแนนไปแล้วหรือยัง (กันการปั๊มคะแนน)
            var existingRating = await _db.Ratings
                .FirstOrDefaultAsync(r => r.IssueId == dto.IssueId && r.UserId == userId);

            if (existingRating != null)
                throw new Exception("You have already rated this issue.");

            // 5. บันทึกคะแนน
            var rating = new Rating
            {
                IssueId = dto.IssueId,
                UserId = userId,
                RatingScore = dto.RatingScore,
                Comment = dto.Comment,
                RatedAt = DateTime.UtcNow
            };

            _db.Ratings.Add(rating);
            await _db.SaveChangesAsync();

            // 6. Return DTO
            var user = await _db.ApplicationUsers.FindAsync(userId);
            return new RatingResultDto
            {
                Id = rating.Id,
                IssueId = rating.IssueId,
                UserName = user?.UserName ?? "Unknown",
                RatingScore = rating.RatingScore,
                Comment = rating.Comment,
                RatedAt = rating.RatedAt
            };
        }

        public async Task<List<RatingResultDto>> GetRatingsByIssueIdAsync(int issueId)
        {
            return await _db.Ratings
                .Where(r => r.IssueId == issueId)
                .Include(r => r.User)
                .Select(r => new RatingResultDto
                {
                    Id = r.Id,
                    IssueId = r.IssueId,
                    UserName = r.User.UserName,
                    RatingScore = r.RatingScore,
                    Comment = r.Comment,
                    RatedAt = r.RatedAt
                })
                .ToListAsync();
        }

        // ... (code เดิม)

        // =====================================================
        // EDIT RATING (USER แก้ไขของตัวเอง)
        // =====================================================
        public async Task<RatingResultDto> EditRatingAsync(string userId, RatingEditDto dto)
        {
            var rating = await _db.Ratings.FindAsync(dto.Id);
            if (rating == null) throw new Exception("Rating not found");

            // 🔒 Security: ต้องเป็นเจ้าของเท่านั้นถึงแก้ได้
            if (rating.UserId != userId)
                throw new Exception("You are not authorized to edit this rating.");

            // อัปเดตข้อมูล
            rating.RatingScore = dto.RatingScore;
            rating.Comment = dto.Comment;
            rating.RatedAt = DateTime.UtcNow; // อัปเดตเวลาล่าสุด

            _db.Ratings.Update(rating);
            await _db.SaveChangesAsync();

            // Return DTO
            var user = await _db.ApplicationUsers.FindAsync(userId);
            return new RatingResultDto
            {
                Id = rating.Id,
                IssueId = rating.IssueId,
                UserName = user?.UserName ?? "Unknown",
                RatingScore = rating.RatingScore,
                Comment = rating.Comment,
                RatedAt = rating.RatedAt
            };
        }

        // =====================================================
        // DELETE RATING (ADMIN ลบคำหยาบ / USER ลบของตัวเอง)
        // =====================================================
        public async Task<bool> DeleteRatingAsync(int id, string userId, bool isAdmin)
        {
            var rating = await _db.Ratings.FindAsync(id);
            if (rating == null) return false;

            // 🔒 Security Logic:
            // 1. ถ้าเป็น Admin -> ลบได้เลย (ใช้กรณีเจอคำหยาบ)
            // 2. ถ้าเป็น User -> ต้องเป็นเจ้าของถึงลบได้
            if (!isAdmin && rating.UserId != userId)
            {
                throw new Exception("You are not authorized to delete this rating.");
            }

            _db.Ratings.Remove(rating);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}