using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.TechnicianDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SD.Role_Admin)]
    public class TechnicianProfileController : ControllerBase
    {
        private readonly ITechnicianProfileService _service;
        private readonly ApiResponse _response;

        public TechnicianProfileController(ITechnicianProfileService service)
        {
            _service = service;
            _response = new ApiResponse();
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

                // ❌ ของเดิม: _response.Result = result; (ทำให้เกิด JSON Loop Error 500)

                // ✅ ของใหม่: ส่งแค่ข้อความ หรือ DTO (ถ้าจำเป็น)
                _response.Result = "Created Successfully";
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message }; // ส่ง Message ย่อๆ พอ
                return StatusCode(500, _response); // เปลี่ยนเป็น 500 เพื่อให้ Frontend รู้ว่าเป็น Server Error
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
                    _response.ErrorMessages.Add("User not found");
                    return NotFound(_response);
                }

                // ❌ ของเดิม: _response.Result = result;

                // ✅ ของใหม่:
                _response.Result = "Updated Successfully";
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
                    _response.ErrorMessages.Add("User not found");
                    return NotFound(_response);
                }

                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "Deleted Successfully";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.Message };
                return BadRequest(_response);
            }
        }

        // =====================================================
        // GET BY ID (อันนี้ Service Return DTO อยู่แล้ว ไม่เป็นไร)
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
                    _response.ErrorMessages.Add("Data not found");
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
        // GET ALL (อันนี้ Service Return DTO อยู่แล้ว ไม่เป็นไร)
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