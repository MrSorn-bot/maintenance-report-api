using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.DepartmentDto
{
    public class DepartmentCreateDTO
    {
        [Required(ErrorMessage = "กรุณากรอกชื่อแผนก")]
        public string Name { get; set; }

        public string ContactInfo { get; set; }
    }
}
