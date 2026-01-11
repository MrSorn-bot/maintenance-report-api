using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.DepartmentDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;
using System.Net;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SD.Role_Admin)] // เฉพาะ Admin จัดการแผนกได้
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly ApiResponse _response;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
            _response = new ApiResponse();
        }

        // ==========================================
        // 🔹 GET ALL: api/Department
        // (ดึงทั้งหมด รวมถึงที่ถูกลบ/Inactive)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _departmentService.GetAllAsync();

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

        // ==========================================
        // 🔹 GET ACTIVE: api/Department/active
        // (ดึงเฉพาะที่ใช้งานอยู่ ไว้โชว์ใน Dropdown)
        // ==========================================
        [HttpGet("active")]
        public async Task<IActionResult> GetAllActive()
        {
            try
            {
                // เรียก Method ใหม่ที่คุณเพิ่งเพิ่มใน Service
                var result = await _departmentService.GetAllActiveAsync();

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

        // ==========================================
        // 🔹 GET BY ID: api/Department/5
        // ==========================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _departmentService.GetByIdAsync(id);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลแผนก");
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

        // ==========================================
        // 🔹 POST: api/Department
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentCreateDTO dto)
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

                var result = await _departmentService.CreateAsync(dto);

                _response.Result = result;
                _response.StatusCode = HttpStatusCode.Created;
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

        // ==========================================
        // 🔹 PUT: api/Department
        // ==========================================
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DepartmentUpdateDTO dto)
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

                var result = await _departmentService.UpdateAsync(dto);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลแผนกที่ต้องการแก้ไข");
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

        // ==========================================
        // 🔹 DELETE: api/Department/5
        // ==========================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _departmentService.DeleteAsync(id);
                if (!success)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลแผนกที่ต้องการลบ");
                    return NotFound(_response);
                }

                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "ลบข้อมูลแผนกเรียบร้อยแล้ว";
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