using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.RatingDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Security.Claims;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _service;

        public RatingController(IRatingService service)
        {
            _service = service;
        }

        // =====================================================
        // POST: api/Rating
        // ให้คะแนน (User ทั่วไป)
        // =====================================================
        [HttpPost]
        [Authorize] // ต้อง Login
        public async Task<IActionResult> CreateRating([FromBody] RatingCreateDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.CreateRatingAsync(userId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }

        // =====================================================
        // GET: api/Rating/{issueId}
        // ดูคะแนนของงานนั้นๆ
        // =====================================================
        [HttpGet("{issueId:int}")]
        public async Task<IActionResult> GetRatings(int issueId)
        {
            var result = await _service.GetRatingsByIssueIdAsync(issueId);
            return Ok(result);
        }

        // ... (code เดิม)

        // =====================================================
        // PUT: api/Rating
        // แก้ไขรีวิว (เฉพาะเจ้าของ)
        // =====================================================
        [HttpPut]
        [Authorize]
        public async Task<IActionResult> EditRating([FromBody] RatingEditDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.EditRatingAsync(userId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }

        // =====================================================
        // DELETE: api/Rating/{id}
        // ลบรีวิว (Admin ลบได้ทุกอัน, User ลบได้แค่ของตัวเอง)
        [HttpDelete("{id:int}")]
        // =====================================================
        [Authorize]
        public async Task<IActionResult> DeleteRating(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // เช็คว่า User คนนี้เป็น Admin หรือไม่
                bool isAdmin = User.IsInRole(SD.Role_Admin);

                var result = await _service.DeleteRatingAsync(id, userId, isAdmin);

                if (!result) return NotFound(new { isSuccess = false, message = "Rating not found" });

                return Ok(new { isSuccess = true, message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }
        [HttpGet("Summary")]
        [Authorize(Roles = SD.Role_Admin)] // จำกัดเฉพาะ Admin เท่านั้น
        public async Task<IActionResult> GetRatingSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                // ✅ ส่ง startDate และ endDate ไปยัง Service เพื่อทำการกรองข้อมูล
                var result = await _service.GetRatingSummaryAsync(startDate, endDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }
    }
}