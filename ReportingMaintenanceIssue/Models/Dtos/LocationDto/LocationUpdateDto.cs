using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.LocationDto
{
    public class LocationUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อสถานที่")]
        public string Name { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
