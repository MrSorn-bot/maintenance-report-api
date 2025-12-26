using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models
{

    //หมวดหมู่ปัญหา
    public class IssueCategory
    {
        [Key]
        public int Id { get; set; }

        public string CategoryName { get; set; }


        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public ICollection<Issue> Issues { get; set; }

    }
}
