using System.ComponentModel.DataAnnotations;

namespace ReportingMaintenanceIssue.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        // ชื่อแผนก
    
        [Required]
        public string Name { get; set; }


        // เบอร์โทรภายใน หรือ Contact ติดต่อหัวหน้าฝ่าย (เผื่อ Admin ต้องโทรตามงานด่วน)
        public string ContactInfo { get; set; }

        // (Optional) สถานะแผนก 
        public bool IsActive { get; set; } = true;

        public ICollection<IssueCategory> IssueCategories { get; set; }
        public ICollection<TechnicianProfile> Members { get; set; }
    }
}
