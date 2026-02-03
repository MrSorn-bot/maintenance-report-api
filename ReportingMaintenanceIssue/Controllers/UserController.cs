using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.UserDto;
using ReportingMaintenanceIssue.Models.Dtos.AuthDto; // ✅ เพิ่ม namespace นี้
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService; // ✅ 1. เพิ่ม AuthService
        protected ApiResponse _response;

        // ✅ 2. เพิ่ม IAuthService ใน Constructor
        public UserController(IUserService userService, IAuthService authService)
        {
            _userService = userService;
            _authService = authService;
            _response = new ApiResponse();
        }

        // =========================================================
        // 1. GET ALL USERS (Admin Only)
        // =========================================================
        [HttpGet]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                _response.Result = users;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                _response.StatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _response);
            }
        }

        // =========================================================
        // 2. GET USER BY ID
        // =========================================================
        [HttpGet("{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUser(string userId)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = new List<string> { "User not found" };
                    return NotFound(_response);
                }

                _response.Result = user;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return StatusCode(500, _response);
            }
        }

        // =========================================================
        // ✅✅ 3. CREATE USER (Admin Only) - เพิ่มใหม่
        // =========================================================
        [HttpPost]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> CreateUser([FromBody] RegisterRequestDTO model)
        {
            try
            {
                // ตรวจสอบข้อมูลเบื้องต้น
                if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("Email and Password are required");
                    return BadRequest(_response);
                }

                // เรียกใช้ Logic การ Register จาก AuthService
                var result = await _authService.RegisterAsync(model);

                if (!result)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("Error while creating user (Email might already exist)");
                    return BadRequest(_response);
                }

                _response.StatusCode = HttpStatusCode.Created;
                _response.IsSuccess = true;
                _response.Result = "User created successfully";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return StatusCode(500, _response);
            }
        }

        // =========================================================
        // 4. UPDATE USER (Admin Only)
        // =========================================================
        [HttpPut("{userId}")]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] UserUpdateDto model)
        {
            try
            {
                if (userId != model.Id)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages = new List<string> { "User ID mismatch" };
                    return BadRequest(_response);
                }

                var isUpdated = await _userService.UpdateUserAsync(model);
                if (!isUpdated)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages = new List<string> { "Error while updating user" };
                    return BadRequest(_response);
                }

                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "User updated successfully";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return StatusCode(500, _response);
            }
        }

        // =========================================================
        // 5. DELETE USER (Admin Only)
        // =========================================================
        [HttpDelete("{userId}")]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            try
            {
                var isDeleted = await _userService.DeleteUserAsync(userId);
                if (!isDeleted)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = new List<string> { "User not found or delete failed" };
                    return NotFound(_response);
                }

                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "User deleted successfully";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return StatusCode(500, _response);
            }
        }
    }
}