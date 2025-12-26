using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models.Dtos.DepartmentDto
{
    public class DepartmentUpdateDTO
    {
        [Required]
        public int Id { get; set; } // ต้องมี ID เพื่อบอกว่าจะแก้แถวไหน

        [Required(ErrorMessage = "กรุณากรอกชื่อแผนก")]
        public string Name { get; set; }

        [StringLength(50)]
        public string ContactInfo { get; set; }

        public bool IsActive { get; set; } // ให้ Admin เปิด-ปิดแผนกได้
    }
}
