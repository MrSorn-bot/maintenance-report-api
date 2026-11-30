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
                    _response.ErrorMessages.Add("Unauthorized: User ID not found.");
                    return Unauthorized(_response);
                }

                var result = await _service.CreateAsync(userId, dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.Created;
                _response.IsSuccess = true;
                return StatusCode((int)HttpStatusCode.Created, _response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { "Error creating issue: " + ex.Message };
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
                if (string.IsNullOrEmpty(userId))
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.Unauthorized;
                    return Unauthorized(_response);
                }

                var result = await _service.GetMyIssuesAsync(userId);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages = new List<string> { "An error occurred while retrieving issues." };
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);
            }
        }

        // =====================================================
        // ADMIN: GET ALL ISSUES
        // =====================================================
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Engineer)]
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
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages = new List<string> { "An error occurred while retrieving issues." };
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);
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
                    _response.ErrorMessages.Add("Issue not found.");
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
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages = new List<string> { "An error occurred while retrieving the issue." };
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);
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
                    _response.ErrorMessages.Add("You do not have permission to update this issue or issue not found.");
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
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { "Error updating issue: " + ex.Message };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ADMIN / TECH: UPDATE STATUS
        // =====================================================
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Engineer)]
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
                    _response.ErrorMessages.Add("Issue not found or invalid status transition.");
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
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { ex.Message }; // Safe to return message here as it's validation logic
                return BadRequest(_response);
            }
        }

        // =====================================================
        // ADMIN: ASSIGN ISSUE (มอบหมายงาน)
        // =====================================================
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPut("assign")]
        public async Task<IActionResult> AssignIssue([FromBody] IssueAssignDto dto)
        {
            try
            {
                var success = await _service.AssignIssueAsync(dto);
                // Note: Service now throws exceptions for logic errors (not found, invalid technician), which are caught below.

                // If service returns (and doesn't throw), it means success.
                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "Issue assigned successfully." };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                // Catch logic errors thrown from Service
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // DELETE ISSUE (Admin OR Owner)
        // =====================================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // 1. Get Current User
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

                // 2. Get Issue to check ownership
                var issue = await _service.GetByIdAsync(id);
                if (issue == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages.Add("Issue not found.");
                    return NotFound(_response);
                }

                // 3. Check Permissions: Must be Admin OR Owner
                if (currentUserRole != SD.Role_Admin && issue.UserId != currentUserId)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.Forbidden;
                    _response.ErrorMessages.Add("You do not have permission to delete this issue.");
                    return ObjectResultWithCode(HttpStatusCode.Forbidden, _response);
                }

                // 4. Delete
                var success = await _service.DeleteAsync(id);
                if (!success)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages.Add("Error occurred while deleting the issue.");
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "Issue deleted successfully." };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages = new List<string> { "An error occurred while deleting." };
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);
            }
        }

        // =====================================================
        // CANCEL ISSUE (User Cancel)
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
                    _response.ErrorMessages.Add("Cannot cancel issue. You might not be the owner or issue not found.");
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                _response.Result = new { message = "Issue cancelled successfully." };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = new List<string> { "Error cancelling issue: " + ex.Message };
                return BadRequest(_response);
            }
        }

        // Helper for Custom Status Code Object Result
        private IActionResult ObjectResultWithCode(HttpStatusCode code, object value)
        {
            return new ObjectResult(value)
            {
                StatusCode = (int)code
            };
        }
    }
}