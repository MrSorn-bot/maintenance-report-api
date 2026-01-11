using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models; // ✅ Import Models
using ReportingMaintenanceIssue.Models.Dtos.TechnicianDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net; // ✅ Import HttpStatusCode

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SD.Role_Admin)]
    public class TechnicianProfileController : ControllerBase
    {
        private readonly ITechnicianProfileService _service;
        private readonly ApiResponse _response; // ✅ 1. ประกาศตัวแปร

        public TechnicianProfileController(ITechnicianProfileService service)
        {
            _service = service;
            _response = new ApiResponse(); // ✅ 2. สร้าง instance
        }

        // =====================================================
        // CREATE
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] TechnicianCreateDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);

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
        // UPDATE
        // =====================================================
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] TechnicianUpdateDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(dto);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลช่างที่ต้องการแก้ไข");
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
        // DELETE
        // =====================================================
        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(string userId)
        {
            try
            {
                var success = await _service.DeleteAsync(userId);
                if (!success)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบรหัสผู้ใช้ช่างที่ต้องการลบ");
                    return NotFound(_response);
                }

                // เปลี่ยนจาก NoContent เป็น Ok พร้อม ApiResponse เพื่อให้ Frontend เช็ค isSuccess ได้ง่าย
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "ลบข้อมูลช่างเรียบร้อยแล้ว";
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
        // GET BY ID
        // =====================================================
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetById(string userId)
        {
            try
            {
                var result = await _service.GetByIdAsync(userId);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลช่าง");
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
        // GET ALL
        // =====================================================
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
    }
}