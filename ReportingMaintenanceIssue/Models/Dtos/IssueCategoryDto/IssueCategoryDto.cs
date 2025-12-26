namespace ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto
{
    public class IssueCategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
}
