using Microsoft.AspNetCore.Identity;

namespace ReportingMaintenanceIssue.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }   // ชื่อ
        public string LastName { get; set; }    // นามสกุล
    }
}
