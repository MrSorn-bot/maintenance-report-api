namespace ReportingMaintenanceIssue.Models
{

    //หมวดหมู่ปัญหา
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public ICollection<Issue> Issues { get; set; }
    }
}
