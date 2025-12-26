using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingMaintenanceIssue.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }   // ชื่อ
        public string LastName { get; set; }    // นามสกุล

        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
        public TechnicianProfile TechnicianProfile { get; set; }

    }
}
