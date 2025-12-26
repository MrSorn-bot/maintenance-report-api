using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.IssueDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Security.Claims;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IssueController : ControllerBase
    {
        private readonly IIssueService _service;

        public IssueController(IIssueService service)
        {
            _service = service;
        }

        // =====================================================
        // USER: CREATE ISSUE
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] IssueCreateDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _service.CreateAsync(userId, dto);
            return Ok(result);
        }

        // =====================================================
        // USER: GET MY ISSUES
        // =====================================================
        [HttpGet("my")]
        public async Task<IActionResult> GetMyIssues()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.GetMyIssuesAsync(userId);
            return Ok(result);
        }

        // =====================================================
        // ADMIN: GET ALL ISSUES
        // =====================================================
        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // =====================================================
        // GET ISSUE DETAIL
        // =====================================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // =====================================================
        // USER: UPDATE OWN ISSUE
        // =====================================================
        [HttpPut("user")]
        public async Task<IActionResult> UserUpdate([FromForm] IssueUserUpdateDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _service.UserUpdateAsync(userId, dto);
            if (result == null)
                return Forbid();

            return Ok(result);
        }

        // =====================================================
        // ADMIN / TECH: UPDATE STATUS
        // =====================================================
        [Authorize(Roles = $"{SD.Role_Admin},{SD.Role_Engineer}")]
        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus([FromBody] IssueUpdateStatusDto dto)
        {
            var result = await _service.UpdateStatusAsync(dto);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
