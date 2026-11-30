using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.RatingDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class RatingService : IRatingService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager; // สำหรับดึงข้อมูล User ตาม Role

        public RatingService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // =====================================================
        // CREATE: ให้คะแนนงานซ่อม (สำหรับ User ผู้แจ้ง)
        // =====================================================
        public async Task<RatingResultDto> CreateRatingAsync(string userId, RatingCreateDto dto)
        {
            // 1. ตรวจสอบว่ามีงานนี้อยู่จริงไหม
            var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == dto.IssueId);
            if (issue == null)
                throw new Exception("Issue not found");

            // 2. ต้องเป็นงานที่ "Completed" แล้วเท่านั้นถึงจะให้คะแนนได้
            if (issue.Status != SD.Status_Completed)
                throw new Exception("You can only rate completed issues.");

            // 3. ตรวจสอบว่าเป็นเจ้าของงานหรือไม่
            if (issue.UserId != userId)
                throw new Exception("You are not authorized to rate this issue.");

            // 4. ตรวจสอบว่าเคยให้คะแนนไปแล้วหรือยัง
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
                UserName = user?.FirstName + " " + user?.LastName,
                RatingScore = rating.RatingScore,
                Comment = rating.Comment,
                RatedAt = rating.RatedAt
            };
        }

        // =====================================================
        // READ: ดึงรายการคะแนนตามรหัสงาน
        // =====================================================
        public async Task<List<RatingResultDto>> GetRatingsByIssueIdAsync(int issueId)
        {
            return await _db.Ratings
                .Where(r => r.IssueId == issueId)
                .Include(r => r.User)
                .Select(r => new RatingResultDto
                {
                    Id = r.Id,
                    IssueId = r.IssueId,
                    UserName = r.User.FirstName + " " + r.User.LastName,
                    RatingScore = r.RatingScore,
                    Comment = r.Comment,
                    RatedAt = r.RatedAt
                })
                .ToListAsync();
        }

        // =====================================================
        // EDIT: แก้ไขคะแนน (เฉพาะเจ้าของ)
        // =====================================================
        public async Task<RatingResultDto> EditRatingAsync(string userId, RatingEditDto dto)
        {
            var rating = await _db.Ratings.FindAsync(dto.Id);
            if (rating == null) throw new Exception("Rating not found");

            if (rating.UserId != userId)
                throw new Exception("You are not authorized to edit this rating.");

            rating.RatingScore = dto.RatingScore;
            rating.Comment = dto.Comment;
            rating.RatedAt = DateTime.UtcNow;

            _db.Ratings.Update(rating);
            await _db.SaveChangesAsync();

            var user = await _db.ApplicationUsers.FindAsync(userId);
            return new RatingResultDto
            {
                Id = rating.Id,
                IssueId = rating.IssueId,
                UserName = user?.FirstName + " " + user?.LastName,
                RatingScore = rating.RatingScore,
                Comment = rating.Comment,
                RatedAt = rating.RatedAt
            };
        }

        // =====================================================
        // DELETE: ลบคะแนน (Admin หรือ เจ้าของ)
        // =====================================================
        public async Task<bool> DeleteRatingAsync(int id, string userId, bool isAdmin)
        {
            var rating = await _db.Ratings.FindAsync(id);
            if (rating == null) return false;

            if (!isAdmin && rating.UserId != userId)
                throw new Exception("You are not authorized to delete this rating.");

            _db.Ratings.Remove(rating);
            await _db.SaveChangesAsync();

            return true;
        }

        // =====================================================
        // REPORT: รายงานสรุปผลสำหรับ Admin (Dashboard) 
        // รองรับการกรองตามวันที่ และแสดงพนักงานทุกคน
        // =====================================================
        public async Task<object> GetRatingSummaryAsync(DateTime? startDate, DateTime? endDate)
        {
            // 1. ตั้งต้น Query สำหรับ Ratings และ Issues แบบ AsNoTracking เพื่อความเร็วในการทำ Report
            var ratingsQuery = _db.Ratings.AsNoTracking().AsQueryable();
            var issuesQuery = _db.Issues.AsNoTracking().AsQueryable();

            // 2. กรองข้อมูลตามช่วงเวลาที่ Frontend ส่งมา (ใช้เงื่อนไขเดียวกันทั้งสอง Table)
            if (startDate.HasValue)
            {
                ratingsQuery = ratingsQuery.Where(r => r.RatedAt >= startDate.Value);
                issuesQuery = issuesQuery.Where(i => i.CreatedAt >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                // ปรับให้ครอบคลุมถึงสิ้นวัน 23:59:59 ของวันที่เลือก
                var endLimit = endDate.Value.Date.AddDays(1).AddTicks(-1);
                ratingsQuery = ratingsQuery.Where(r => r.RatedAt <= endLimit);
                issuesQuery = issuesQuery.Where(i => i.CreatedAt <= endLimit);
            }

            // 3. คำนวณภาพรวม (Overall)
            var totalReviews = await ratingsQuery.CountAsync();
            double overallAverage = totalReviews > 0
                ? Math.Round(await ratingsQuery.AverageAsync(r => (double)r.RatingScore), 2)
                : 0;

            // 4. สรุปคะแนนแยกตามหมวดหมู่ (CategoryStats) - จากเวอร์ชันเก่า
            var categorySummary = await ratingsQuery
                .Include(r => r.Issue).ThenInclude(i => i.Category)
                .GroupBy(r => r.Issue.Category.CategoryName)
                .Select(g => new {
                    CategoryName = g.Key,
                    AverageScore = Math.Round(g.Average(r => (double)r.RatingScore), 2),
                    ReviewCount = g.Count()
                })
                .OrderByDescending(x => x.AverageScore)
                .ToListAsync();

            // 5. รายงานพนักงานทุกคนที่มี Role เป็น Engineer (TechnicianStats) - รวมสถิติสถานะงานจากเวอร์ชันใหม่
            string targetRole = SD.Role_Engineer;

            var technicianStats = await (from user in _db.ApplicationUsers
                                         join userRole in _db.UserRoles on user.Id equals userRole.UserId
                                         join role in _db.Roles on userRole.RoleId equals role.Id
                                         where role.Name == targetRole
                                         select new
                                         {
                                             TechnicianId = user.Id,
                                             TechnicianName = user.FirstName + " " + user.LastName,

                                             // 📊 สถิติสถานะงานแยกตามประเภท (อ้างอิงจาก issuesQuery ที่กรองวันที่แล้ว)
                                             Assigned = issuesQuery.Count(i => i.AssignedToId == user.Id && i.Status == SD.Status_Assigned),
                                             InProgress = issuesQuery.Count(i => i.AssignedToId == user.Id && i.Status == SD.Status_InProgress),
                                             Completed = issuesQuery.Count(i => i.AssignedToId == user.Id && i.Status == SD.Status_Completed),
                                             Cancelled = issuesQuery.Count(i => i.AssignedToId == user.Id && i.Status == SD.Status_Cancelled),
                                             Pending = issuesQuery.Count(i => i.AssignedToId == user.Id && i.Status == SD.Status_Pending),

                                             // ⭐ คะแนนเฉลี่ยของการทำงาน (อ้างอิงจาก ratingsQuery ที่กรองวันที่แล้ว)
                                             AverageScore = Math.Round(ratingsQuery
                                                 .Where(r => r.Issue.AssignedToId == user.Id)
                                                 .Average(r => (double?)r.RatingScore) ?? 0, 2),

                                             // นับจำนวนงานที่ถูกรีวิวในช่วงเวลานั้น
                                             TotalJobsReviewed = ratingsQuery
                                                 .Count(r => r.Issue.AssignedToId == user.Id)
                                         })
                                         .OrderByDescending(x => x.AverageScore)
                                         .ToListAsync();

            // 6. ส่งออก Object ที่รวมข้อมูลทุกอย่างครบถ้วน
            return new
            {
                OverallAverage = overallAverage,
                TotalReviews = totalReviews,
                CategoryStats = categorySummary, // ข้อมูลจากเวอร์ชันเก่า
                TechnicianStats = technicianStats // ข้อมูลที่อัปเกรดสถานะงานจากเวอร์ชันใหม่
            };
        }
    }
}