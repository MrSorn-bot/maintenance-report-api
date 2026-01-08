using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.TechnicianDto
{
    public class TechnicianCreateDto
    {


        [Required]
        public string UserId { get; set; }  // อ้างอิงไปที่ ApplicationUser

        public int? DepartmentId { get; set; }

        [Required]
        public string Position { get; set; }

        public string Expertise { get; set; }

        [Required]
        public DateTime HireDate { get; set; }
        public string Shift { get; set; }

        public IFormFile? Image { get; set; }



        // ตอนสร้างใหม่ ให้เริ่ม OffDuty เสมอ
        public string CurrentStatus { get; set; } = "OffDuty";


    }
}
