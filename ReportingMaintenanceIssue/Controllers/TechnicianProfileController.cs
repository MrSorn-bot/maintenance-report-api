using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.TechnicianDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SD.Role_Admin)]
    public class TechnicianProfileController : ControllerBase
    {
        private readonly ITechnicianProfileService _service;

        public TechnicianProfileController(ITechnicianProfileService service)
        {
            _service = service;
        }

        // =====================================================
        // CREATE
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] TechnicianCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

        // =====================================================
        // UPDATE
        // =====================================================
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] TechnicianUpdateDto dto)
        {
            var result = await _service.UpdateAsync(dto);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // =====================================================
        // DELETE
        // =====================================================
        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(string userId)
        {
            var success = await _service.DeleteAsync(userId);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // =====================================================
        // GET BY ID
        // =====================================================
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetById(string userId)
        {
            var result = await _service.GetByIdAsync(userId);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // =====================================================
        // GET ALL
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
    }
}
