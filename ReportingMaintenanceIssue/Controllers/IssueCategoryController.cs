using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto;
using ReportingMaintenanceIssue.Service.IService;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueCategoryController : ControllerBase
    {
        private readonly IIssueCategoryService _service;

        public IssueCategoryController(IIssueCategoryService service)
        {
            _service = service;
        }

        // ===============================
        // GET: api/IssueCategory
        // ===============================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // ===============================
        // GET: api/IssueCategory/5
        // ===============================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(new { message = "ไม่พบหมวดหมู่ปัญหา" });

            return Ok(result);
        }

        // ===============================
        // POST: api/IssueCategory
        // ===============================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] IssueCategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // ===============================
        // PUT: api/IssueCategory/5
        // ===============================
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] IssueCategoryUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "ID ไม่ตรงกัน" });

            var result = await _service.UpdateAsync(dto);
            if (result == null)
                return NotFound(new { message = "ไม่พบหมวดหมู่ปัญหา" });

            return Ok(result);
        }

        // ===============================
        // DELETE: api/IssueCategory/5
        // ===============================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = "ไม่พบหมวดหมู่ปัญหา" });

            return NoContent();
        }
    }
}
