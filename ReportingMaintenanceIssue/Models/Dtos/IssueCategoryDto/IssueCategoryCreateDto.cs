using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto
{
    public class IssueCategoryCreateDto
    {
        [Required]
        public string CategoryName { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }
}
