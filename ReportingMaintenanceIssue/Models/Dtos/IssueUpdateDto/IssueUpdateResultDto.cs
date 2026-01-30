namespace ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto
{
    public class IssueUpdateResultDto
    {
        public int Id { get; set; }
        public int IssueId { get; set; }
        public string TechnicianName { get; set; } // ชื่อช่าง
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}