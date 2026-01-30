using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueCreateDto
    {
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required(ErrorMessage = "กรุณากรอกหัวข้อปัญหา")]
        public string Title { get; set; }

        [Required(ErrorMessage = "กรุณากรอกรายละเอียด")]
        public string Description { get; set; }
        public double? Latitude { get; set; }  // พิกัดจุดเกิดเหตุ (Nullable)
        public double? Longitude { get; set; } // พิกัดจุดเกิดเหตุ (Nullable)

        // รูป (optional)
        public IFormFile? Image { get; set; }
    }

}
