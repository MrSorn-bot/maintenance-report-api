using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReportingMaintenanceIssue.Models.Dtos.LocationDto;
using ReportingMaintenanceIssue.Service.IService;

namespace ReportingMaintenanceIssue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        // GET: api/location
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var locations = await _locationService.GetAllAsync();
            return Ok(locations);
        }

        // GET: api/location/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var location = await _locationService.GetByIdAsync(id);
            if (location == null)
                return NotFound();

            return Ok(location);
        }

        // POST: api/location
        [HttpPost]
        public async Task<IActionResult> Create(LocationCreateDto dto)
        {
            var result = await _locationService.CreateAsync(dto);
            return Ok(result);
        }

        // PUT: api/location
        [HttpPut]
        public async Task<IActionResult> Update(LocationUpdateDto dto)
        {
            var result = await _locationService.UpdateAsync(dto);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // DELETE: api/location/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _locationService.DeleteAsync(id);
            if (!success)
                return NotFound();

            return Ok(new { message = "ลบสถานที่เรียบร้อยแล้ว" });
        }
    }
}
