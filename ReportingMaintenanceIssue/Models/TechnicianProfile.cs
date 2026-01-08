using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingMaintenanceIssue.Models
{
    public class TechnicianProfile
    {
        [Key, ForeignKey("User")]
        public string UserId { get; set; }

        // เชื่อมกลับไปหา User
        public ApplicationUser User { get; set; }

        // --- ข้อมูลรายละเอียดพนักงาน ---
        public int? DepartmentId { get; set; }
        public Department Department { get; set; } // รหัสพนักงาน



        public string Position { get; set; } // ตำแหน่ง เช่น "หัวหน้าช่าง", "ช่างฝึกหัด"

        public string Expertise { get; set; } // ความเชี่ยวชาญ เช่น "ซ่อมแอร์, เดินสายไฟ"

        public DateTime HireDate { get; set; } // วันเริ่มงาน

        public string Shift { get; set; } // กะการทำงาน เช่น "08:00-17:00", "Night Shift"

        public string? ImagePath { get; set; }



        public string CurrentStatus { get; set; }= "OffDuty";

    }
}
