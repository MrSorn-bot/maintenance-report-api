using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto
{
    public class IssueUpdateEditDto
    {
        [Required]
        public int Id { get; set; } // ID ของ IssueUpdate ที่จะแก้

        [Required]
        public string Description { get; set; }

        public IFormFile? NewImage { get; set; } // รูปใหม่ (ถ้าจะเปลี่ยน)
    }
}