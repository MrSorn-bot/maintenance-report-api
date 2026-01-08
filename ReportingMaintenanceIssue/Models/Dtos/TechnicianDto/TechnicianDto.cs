namespace ReportingMaintenanceIssue.Models.Dtos.TechnicianDto
{
    public class TechnicianDto
    {
        public string UserId { get; set; }

        public int? DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string FirstName { get; set; }   // มาจาก ApplicationUser
        public string LastName { get; set; }   // มาจาก ApplicationUser

        public string Email { get; set; }

        public string Position { get; set; }

        public string? Expertise { get; set; }

        public DateTime HireDate { get; set; }

        public string? Shift { get; set; }
        public string? ImagePath { get; set; }


        public string CurrentStatus { get; set; }
    }
}
