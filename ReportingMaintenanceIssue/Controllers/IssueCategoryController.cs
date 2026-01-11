using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models; // ✅ Import Models
using ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto;
using ReportingMaintenanceIssue.Service.IService;
using System.Net; // ✅ Import HttpStatusCode

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueCategoryController : ControllerBase
    {
        private readonly IIssueCategoryService _service;
        private readonly ApiResponse _response; // ✅ 1. ประกาศตัวแปร

        public IssueCategoryController(IIssueCategoryService service)
        {
            _service = service;
            _response = new ApiResponse(); // ✅ 2. สร้าง instance
        }

        // ===============================
        // GET: api/IssueCategory
        // ===============================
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

        // ===============================
        // GET: api/IssueCategory/5
        // ===============================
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
                    _response.ErrorMessages.Add("ไม่พบหมวดหมู่ปัญหา");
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

        // ===============================
        // POST: api/IssueCategory
        // ===============================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] IssueCategoryCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.Result = ModelState;
                    return BadRequest(_response);
                }

                var result = await _service.CreateAsync(dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.Created;
                _response.IsSuccess = true;

                // ใช้ Ok(_response) เพื่อคงรูปแบบ Wrapper ไว้ (แม้จะเป็น Created)
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }

        // ===============================
        // PUT: api/IssueCategory/5
        // ===============================
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] IssueCategoryUpdateDto dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages.Add("ID ไม่ตรงกัน");
                    return BadRequest(_response);
                }

                var result = await _service.UpdateAsync(dto);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบหมวดหมู่ปัญหาที่ต้องการแก้ไข");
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

        // ===============================
        // DELETE: api/IssueCategory/5
        // ===============================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _service.DeleteAsync(id);
                if (!success)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบหมวดหมู่ปัญหาที่ต้องการลบ");
                    return NotFound(_response);
                }

                // เปลี่ยนจาก NoContent() เป็น Ok(_response) เพื่อให้ Frontend เช็ค isSuccess ได้
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "ลบหมวดหมู่ปัญหาเรียบร้อยแล้ว";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return BadRequest(_response);
            }
        }
    }
}