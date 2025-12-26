using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.LocationDto
{
    public class LocationCreateDto
    {
        [Required(ErrorMessage = "กรุณากรอกชื่อสถานที่")]
        public string Name { get; set; }
    }
}
