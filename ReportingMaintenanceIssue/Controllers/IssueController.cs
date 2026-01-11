using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models; // ✅ Import Models
using ReportingMaintenanceIssue.Models.Dtos.IssueDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net; // ✅ Import HttpStatusCode
using System.Security.Claims;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IssueController : ControllerBase
    {
        private readonly IIssueService _service;
        private readonly ApiResponse _response; // ✅ 1. ประกาศตัวแปร

        public IssueController(IIssueService service)
        {
            _service = service;
            _response = new ApiResponse(); // ✅ 2. สร้าง instance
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
                    _response.ErrorMessages.Add("ไม่พบข้อมูลผู้ใช้งาน (Token อาจหมดอายุ)");
                    return Unauthorized(_response);
                }

                var result = await _service.CreateAsync(userId, dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK; // หรือ Created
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

                // กรณี Service return null แปลว่าไม่ใช่เจ้าของ หรือหาใบงานไม่เจอ
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.Forbidden;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("คุณไม่มีสิทธิ์แก้ไขใบงานนี้ หรือไม่พบใบงาน");

                    // Return 403 พร้อม Response Body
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

        // Helper สำหรับ Return StatusCode อื่นๆ พร้อม Body
        private IActionResult ObjectResultWithCode(HttpStatusCode code, object value)
        {
            var result = new ObjectResult(value)
            {
                StatusCode = (int)code
            };
            return result;
        }
    }
}