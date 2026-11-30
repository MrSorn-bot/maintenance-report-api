namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueDto
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public string Status { get; set; }

        public string UserId { get; set; }
        public string UserName { get; set; }   // ผู้แจ้ง

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public int LocationId { get; set; }
        public string LocationName { get; set; }

        public string? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? AssignedToDepartment { get; set; }
        public string? AssignedToExpertise { get; set; }

        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

}
