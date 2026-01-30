using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueUserUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int LocationId { get; set; }
        public double? Latitude { get; set; }  // พิกัดจุดเกิดเหตุ (Nullable)
        public double? Longitude { get; set; } // พิกัดจุดเกิดเหตุ (Nullable)


        public IFormFile? Image { get; set; } // optional
    }
}
