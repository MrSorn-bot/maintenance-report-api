using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models
{
    public class IssueUpdate
    {
        [Key]

        public int Id { get; set; }

        public int IssueId { get; set; }
        public Issue Issue { get; set; }

        public string TechnicianId { get; set; }
        public ApplicationUser Technician { get; set; }

        public string Description { get; set; }
        public string ImagePath { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
