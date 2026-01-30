using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models
{
    //แจ้งปัญหา
    public class Issue
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }               // ผู้แจ้ง
        public ApplicationUser User { get; set; }

        public int CategoryId { get; set; }              // หมวดหมู่ปัญหา
        public IssueCategory Category { get; set; }

        public string Status { get; set; }

        public string? AssignedToId { get; set; }        // เจ้าหน้าที่
        public ApplicationUser AssignedTo { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public int LocationId { get; set; }          // สถานที่เกิดปัญหา
        public Location Location { get; set; }
        public string ImagePath { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public double? Latitude { get; set; }  // พิกัดจุดเกิดเหตุ (Nullable)
        public double? Longitude { get; set; } // พิกัดจุดเกิดเหตุ (Nullable)

        public ICollection<IssueUpdate> Updates { get; set; }
        public ICollection<Rating> Ratings { get; set; }

    }
}
