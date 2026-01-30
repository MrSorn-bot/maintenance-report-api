using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity; // ✅ Import Identity
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models; // ✅ Import Models (ApplicationUser)
using ReportingMaintenanceIssue.Models.Dtos.AuthDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility; // ✅ Import SD
using System.Net; // ✅ Import HttpStatusCode

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager; // ✅ 1. เพิ่ม UserManager
        private readonly ApiResponse _response; // ✅ 2. เพิ่ม ApiResponse (เพื่อให้เหมือน IssueController)

        public AuthController(
            IAuthService authService,
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager) // ✅ Inject เข้ามา
        {
            _authService = authService;
            _db = db;
            _userManager = userManager;
            _response = new ApiResponse();
        }

        // ==========================================
        //  ดึงรายชื่อ User ทั้งหมด (User ทั่วไป)
        // ==========================================
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _db.ApplicationUsers
                    .Select(u => new
                    {
                        Id = u.Id,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName
                    })
                    .ToListAsync();

                _response.Result = users;
                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // ==========================================
        // ✅ ดึงรายชื่อช่าง (Technicians) - สำหรับ Dropdown
        // ==========================================
        [HttpGet("technicians")]
        [Authorize] // ต้อง Login ก่อน
        public async Task<IActionResult> GetTechnicians()
        {
            try
            {
                // ดึง User ที่มี Role เป็น Engineer (หรือ Technician ตามที่คุณตั้งใน SD)
                var technicians = await _userManager.GetUsersInRoleAsync(SD.Role_Engineer);

                var result = technicians.Select(u => new
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email
                });

                _response.Result = result;
                _response.IsSuccess = true;
                _response.StatusCode = HttpStatusCode.OK;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // ==========================================
        //  REGISTER
        // ==========================================
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDTO request)
        {
            var result = await _authService.RegisterAsync(request);
            if (!result)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages.Add("Register failed");
                return BadRequest(_response);
            }

            _response.IsSuccess = true;
            _response.Result = "Register success";
            return Ok(_response);
        }

        // ==========================================
        //  LOGIN
        // ==========================================
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            var loginResponse = await _authService.LoginAsync(request);
            if (!loginResponse.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages.Add(loginResponse.Message);
                return Unauthorized(_response);
            }

            _response.IsSuccess = true;
            _response.Result = loginResponse;
            return Ok(_response);
        }
    }
}