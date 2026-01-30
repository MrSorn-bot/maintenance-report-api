using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.RatingDto
{
    public class RatingEditDto
    {
        [Required]
        public int Id { get; set; } // ID ของ Rating ที่จะแก้

        [Required]
        [Range(1, 5, ErrorMessage = "Score must be between 1 and 5")]
        public int RatingScore { get; set; }

        public string? Comment { get; set; }
    }
}