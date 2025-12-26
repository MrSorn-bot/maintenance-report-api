using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueCategoryDto
{
    public class IssueCategoryUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }

}
