using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Security.Claims;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ต้อง Login ก่อนถึงจะใช้ได้
    public class IssueUpdateController : ControllerBase
    {
        private readonly IIssueUpdateService _service;

        public IssueUpdateController(IIssueUpdateService service)
        {
            _service = service;
        }

        // =====================================================
        // POST: api/IssueUpdate
        // ช่างบันทึกความคืบหน้า (ส่งรูปได้ต้องใช้ FromForm)
        // =====================================================
        [HttpPost]
        [Authorize(Roles = $"{SD.Role_Admin},{SD.Role_Engineer}")] // เฉพาะ Admin หรือ ช่าง
        public async Task<IActionResult> Create([FromForm] IssueUpdateCreateDto dto)
        {
            try
            {
                // ดึง ID ของคนที่ Login อยู่ (ช่าง)
                var technicianId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _service.CreateUpdateAsync(technicianId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }

        // =====================================================
        // GET: api/IssueUpdate/history/{issueId}
        // ดูประวัติการอัปเดตของงาน ID นั้นๆ
        // =====================================================
        [HttpGet("history/{issueId:int}")]
        public async Task<IActionResult> GetHistory(int issueId)
        {
            var result = await _service.GetHistoryByIssueIdAsync(issueId);
            return Ok(result);
        }

        // ... (code เดิม)

        // =====================================================
        // PUT: api/IssueUpdate
        // แก้ไขข้อมูล (ต้องเป็นเจ้าของเท่านั้น)
        // =====================================================
        [HttpPut]
        [Authorize(Roles = $"{SD.Role_Admin},{SD.Role_Engineer}")]
        public async Task<IActionResult> Edit([FromForm] IssueUpdateEditDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.EditUpdateAsync(dto.Id, userId, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }

        // =====================================================
        // DELETE: api/IssueUpdate/{id}
        // ลบข้อมูล
        // =====================================================
        [HttpDelete("{id:int}")]
        [Authorize(Roles = $"{SD.Role_Admin},{SD.Role_Engineer}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.DeleteUpdateAsync(id, userId);

                if (!result) return NotFound(new { isSuccess = false, message = "Update log not found" });

                return Ok(new { isSuccess = true, message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
        }
    }
}