using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.DepartmentDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SD.Role_Admin)] // เฉพาะ Admin จัดการแผนกได้
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // 🔹 GET: api/Department
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _departmentService.GetAllAsync();
            return Ok(result);
        }

        // 🔹 GET: api/Department/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _departmentService.GetByIdAsync(id);
            if (result == null)
                return NotFound("ไม่พบข้อมูลแผนก");

            return Ok(result);
        }

        // 🔹 POST: api/Department
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _departmentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // 🔹 PUT: api/Department
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DepartmentUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _departmentService.UpdateAsync(dto);
            if (result == null)
                return NotFound("ไม่พบข้อมูลแผนก");

            return Ok(result);
        }

        // 🔹 DELETE: api/Department/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _departmentService.DeleteAsync(id);
            if (!success)
                return NotFound("ไม่พบข้อมูลแผนก");

            return NoContent(); // 204
        }
    }
}
