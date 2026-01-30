namespace ReportingMaintenanceIssue.Models.Dtos.UserDto
{
    public class UserUpdateDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; } // กรณี Admin แก้ไข Role ได้
    }
}
