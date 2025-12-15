namespace ReportingMaintenanceIssue.Models
{
    //แจ้งปัญหา
    public class Issue
    {
        public int IssueId { get; set; }

        public string UserId { get; set; }               // ผู้แจ้ง
        public ApplicationUser User { get; set; }

        public int CategoryId { get; set; }              // หมวดหมู่ปัญหา
        public Category Category { get; set; }

        public int StatusId { get; set; }                // สถานะ
        public IssueStatus Status { get; set; }

        public string? AssignedToId { get; set; }        // เจ้าหน้าที่
        public ApplicationUser AssignedTo { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public string Location { get; set; }
        public string ImagePath { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<IssueUpdate> Updates { get; set; }
        public ICollection<Rating> Ratings { get; set; }
    }
}
