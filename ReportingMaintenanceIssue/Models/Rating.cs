using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }
         

        public int IssueId { get; set; }
        public Issue Issue { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int RatingScore { get; set; }   // 1–5
        public string Comment { get; set; }

        public DateTime RatedAt { get; set; }
    }
}
