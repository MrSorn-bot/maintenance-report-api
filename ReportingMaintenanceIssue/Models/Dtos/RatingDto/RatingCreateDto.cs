using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.RatingDto
{
    public class RatingCreateDto
    {
        [Required]
        public int IssueId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Score must be between 1 and 5")]
        public int RatingScore { get; set; } // บังคับค่า 1-5

        public string? Comment { get; set; }
    }
}