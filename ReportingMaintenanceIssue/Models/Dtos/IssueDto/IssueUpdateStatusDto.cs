using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueUpdateStatusDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } // Pending, OnRepair, Completed, Cancelled

        public string? AssignedToId { get; set; } // มอบหมายช่าง (Admin)
    }
}
