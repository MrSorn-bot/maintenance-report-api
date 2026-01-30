using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.IssueUpdateDto
{
    public class IssueUpdateCreateDto
    {
        [Required]
        public int IssueId { get; set; }

        [Required]
        public string Description { get; set; }

        public IFormFile? Image { get; set; }

        // Optional: ถ้าอยากให้อัปเดตสถานะงานหลักไปพร้อมกันเลย (เช่น กำลังซ่อม -> ซ่อมเสร็จ)
        public string? NewStatus { get; set; }
    }
}