using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.IssueDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net;
using System.Security.Claims;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IssueController : ControllerBase
    {
        private readonly IIssueService _service;
        private readonly ApiResponse _response;

        public IssueController(IIssueService service)
        {
            _service = service;
            _response = new ApiResponse();
        }

        // =====================================================
        // USER: CREATE ISSUE
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] IssueCreateDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.Unauthorized;
                    return Unauthorized(_response);
                }

                var result = await _service.CreateAsync(userId, dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.Created;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // USER: GET MY ISSUES
        // =====================================================
        [HttpGet("my")]
        public async Task<IActionResult> GetMyIssues()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.GetMyIssuesAsync(userId);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ADMIN: GET ALL ISSUES
        // =====================================================
        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // GET ISSUE DETAIL
        // =====================================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลใบแจ้งซ่อม");
                    return NotFound(_response);
                }

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // USER: UPDATE OWN ISSUE
        // =====================================================
        [HttpPut("user")]
        public async Task<IActionResult> UserUpdate([FromForm] IssueUserUpdateDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _service.UserUpdateAsync(userId, dto);

                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.Forbidden;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("คุณไม่มีสิทธิ์แก้ไขใบงานนี้ หรือไม่พบใบงาน");
                    return ObjectResultWithCode(HttpStatusCode.Forbidden, _response);
                }

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ADMIN / TECH: UPDATE STATUS
        // =====================================================
        [Authorize(Roles = $"{SD.Role_Admin},{SD.Role_Engineer}")]
        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus([FromBody] IssueUpdateStatusDto dto)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(dto);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบใบงาน หรือสถานะไม่ถูกต้อง");
                    return NotFound(_response);
                }

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ✅ ADMIN: ASSIGN ISSUE (มอบหมายงาน)
        // =====================================================
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPut("assign")]
        public async Task<IActionResult> AssignIssue([FromBody] IssueAssignDto dto)
        {
            try
            {
                var success = await _service.AssignIssueAsync(dto);
                if (!success)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages.Add("ไม่สามารถมอบหมายงานได้ (ไม่พบใบงาน หรือ Engineer ID ไม่ถูกต้อง)");
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "มอบหมายงานเรียบร้อยแล้ว" };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ✅ DELETE ISSUE (Admin OR Owner)
        // =====================================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // 1. ดึงข้อมูล User ปัจจุบัน
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

                // 2. ดึงข้อมูลงานที่จะลบ เพื่อตรวจสอบเจ้าของ
                var issue = await _service.GetByIdAsync(id);
                if (issue == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages.Add("ไม่พบใบแจ้งซ่อม");
                    return NotFound(_response);
                }

                // 3. ตรวจสอบสิทธิ์: ต้องเป็น Admin หรือเป็น เจ้าของงาน
                if (currentUserRole != SD.Role_Admin && issue.UserId != currentUserId)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.Forbidden;
                    _response.ErrorMessages.Add("คุณไม่มีสิทธิ์ลบรายการนี้");
                    return ObjectResultWithCode(HttpStatusCode.Forbidden, _response);
                }

                // 4. สั่งลบ
                var success = await _service.DeleteAsync(id);
                if (!success)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages.Add("เกิดข้อผิดพลาดในการลบ");
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "ลบรายการเรียบร้อยแล้ว" };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ✅ CANCEL ISSUE (User ยกเลิก)
        // =====================================================
        [HttpPut("cancel/{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var success = await _service.CancelAsync(id, userId);

                if (!success)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages.Add("ไม่สามารถยกเลิกได้ (คุณไม่ใช่เจ้าของ หรือใบงานไม่พบ)");
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "ยกเลิกรายการเรียบร้อยแล้ว" };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // Helper สำหรับ Return StatusCode Custom
        private IActionResult ObjectResultWithCode(HttpStatusCode code, object value)
        {
            return new ObjectResult(value)
            {
                StatusCode = (int)code
            };
        }
    }
}