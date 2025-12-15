namespace ReportingMaintenanceIssue.Models
{
    //สถาณะปัญหา
    public class IssueStatus
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }

        public ICollection<Issue> Issues { get; set; }
    }
}
