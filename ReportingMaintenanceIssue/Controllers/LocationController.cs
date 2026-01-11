using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models; // ✅ อย่าลืม import Models
using ReportingMaintenanceIssue.Models.Dtos.LocationDto;
using ReportingMaintenanceIssue.Service.IService;
using System.Net; // ✅ ต้องใช้สำหรับ HttpStatusCode

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;
        private readonly ApiResponse _response; // ✅ 1. ประกาศตัวแปร response

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
            _response = new ApiResponse(); // ✅ 2. สร้าง instance เตรียมไว้
        }

        // GET: api/location
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var locations = await _locationService.GetAllAsync();

                // ✅ 3. หุ้มข้อมูลใส่ Result
                _response.Result = locations;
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

        // GET: api/location/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var location = await _locationService.GetByIdAsync(id);

                if (location == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบข้อมูลสถานที่"); // เพิ่มข้อความ Error
                    return NotFound(_response);
                }

                _response.Result = location;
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

        // POST: api/location
        [HttpPost]
        public async Task<IActionResult> Create(LocationCreateDto dto)
        {
            try
            {
                var result = await _locationService.CreateAsync(dto);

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

        // PUT: api/location
        [HttpPut]
        public async Task<IActionResult> Update(LocationUpdateDto dto)
        {
            try
            {
                var result = await _locationService.UpdateAsync(dto);
                if (result == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบรหัสสถานที่ที่ต้องการแก้ไข");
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

        // DELETE: api/location/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _locationService.DeleteAsync(id);
                if (!success)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ErrorMessages.Add("ไม่พบรหัสสถานที่ที่ต้องการลบ");
                    return NotFound(_response);
                }

                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.Result = "ลบสถานที่เรียบร้อยแล้ว"; // ส่งข้อความกลับไปใน Result หรือจะปล่อยว่างก็ได้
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