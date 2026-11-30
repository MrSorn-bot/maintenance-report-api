using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models; // อย่าลืม Import ApiResponse
using ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net;
using System.Security.Claims;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ต้อง Login เท่านั้น
    public class IssueUpdateController : ControllerBase
    {
        private readonly IIssueUpdateService _service;
        private readonly ApiResponse _response; // เพิ่มตัวแปร Response มาตรฐาน

        public IssueUpdateController(IIssueUpdateService service)
        {
            _service = service;
            _response = new ApiResponse(); // Initialize
        }

        // =====================================================
        // 1. CREATE (ช่างบันทึกความคืบหน้า)
        // =====================================================
        [HttpPost]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Engineer)] // Admin หรือ ช่าง
        public async Task<IActionResult> Create([FromForm] IssueUpdateCreateDto dto)
        {
            try
            {
                var technicianId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(technicianId))
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.Unauthorized;
                    return Unauthorized(_response);
                }

                var result = await _service.CreateUpdateAsync(technicianId, dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.Created;
                _response.IsSuccess = true;
                return StatusCode((int)HttpStatusCode.Created, _response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // 2. GET HISTORY (ดูประวัติ)
        // =====================================================
        [HttpGet("history/{issueId:int}")]
        public async Task<IActionResult> GetHistory(int issueId)
        {
            try
            {
                var result = await _service.GetHistoryByIssueIdAsync(issueId);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // 3. EDIT (แก้ไขข้อมูล)
        // =====================================================
        [HttpPut]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Engineer)] // เพิ่ม Role ให้ชัดเจน
        public async Task<IActionResult> Edit([FromForm] IssueUpdateEditDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.EditUpdateAsync(dto.Id, userId, dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // 4. DELETE (ลบข้อมูล) - [FIXED Authorize]
        // =====================================================
        [HttpDelete("{id:int}")]
        // ✅ แก้ตรงนี้: ให้ Engineer ลบของตัวเองได้ด้วย (Service จะเช็คความเป็นเจ้าของอีกที)
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Engineer)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.DeleteUpdateAsync(id, userId);

                if (!result)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages.Add("Update log not found or permission denied.");
                    return NotFound(_response);
                }

                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "Deleted successfully" };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }
    }
}