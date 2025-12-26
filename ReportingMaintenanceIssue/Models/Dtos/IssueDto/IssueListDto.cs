namespace ReportingMaintenanceIssue.Models.Dtos.IssueDto
{
    public class IssueListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }

        public string CategoryName { get; set; }
        public string LocationName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
