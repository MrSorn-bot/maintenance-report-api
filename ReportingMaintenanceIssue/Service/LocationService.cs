using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.LocationDto;
using ReportingMaintenanceIssue.Service.IService;

namespace ReportingMaintenanceIssue.Service
{
    public class LocationService : ILocationService
    {
        private readonly ApplicationDbContext _db;

        public LocationService(ApplicationDbContext db)
        {
            _db = db;
        }

  

        // CREATE
        public async Task<LocationDto> CreateAsync(LocationCreateDto dto)
        {
            var location = new Location
            {
                Name = dto.Name,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude

            };

            _db.Locations.Add(location);
            await _db.SaveChangesAsync();

            return MapToDto(location);
        }

        // GET ALL
        public async Task<List<LocationDto>> GetAllAsync()
        {
            return await _db.Locations
                .AsNoTracking()
                .Select(l => MapToDto(l))
                .ToListAsync();
        }

        // GET BY ID
        public async Task<LocationDto?> GetByIdAsync(int id)
        {
            var location = await _db.Locations.FindAsync(id);
            if (location == null) return null;

            return MapToDto(location);
        }

        // UPDATE
        // UPDATE
        public async Task<LocationDto?> UpdateAsync(LocationUpdateDto dto)
        {
            var location = await _db.Locations.FindAsync(dto.Id);
            if (location == null) return null;

            // อัปเดตข้อมูลเดิม
            location.Name = dto.Name;

            // ✅ เพิ่มบรรทัดนี้เพื่ออัปเดตพิกัด
            location.Latitude = dto.Latitude;
            location.Longitude = dto.Longitude;

            await _db.SaveChangesAsync();

            return MapToDto(location);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var location = await _db.Locations.FindAsync(id);
            if (location == null) return false;

            _db.Locations.Remove(location);
            await _db.SaveChangesAsync();
            return true;
        }

        // 🔁 Mapper
        private static LocationDto MapToDto(Location l)
        {
            return new LocationDto
            {
                Id = l.Id,
                Name = l.Name,

                // ✅ เพิ่มการ Map ค่าตรงนี้
        Latitude = l.Latitude,
                Longitude = l.Longitude
            };
        }
    }
}
