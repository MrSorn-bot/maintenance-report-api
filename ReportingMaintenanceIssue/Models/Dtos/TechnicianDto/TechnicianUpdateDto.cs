using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingMaintenanceIssue.Models.Dtos.TechnicianDto
{
    public class TechnicianUpdateDto
    {

        public string UserId { get; set; }
        public int? DepartmentId { get; set; }

        public string Position { get; set; } // ตำแหน่ง เช่น "หัวหน้าช่าง", "ช่างฝึกหัด"

        public string Expertise { get; set; } // ความเชี่ยวชาญ เช่น "ซ่อมแอร์, เดินสายไฟ"

        public DateTime HireDate { get; set; } // วันเริ่มงาน

        public string Shift { get; set; } // กะการทำงาน เช่น "08:00-17:00", "Night Shift"
        public IFormFile? Image { get; set; }

        public string CurrentStatus { get; set; } = "OffDuty";


    }

}

