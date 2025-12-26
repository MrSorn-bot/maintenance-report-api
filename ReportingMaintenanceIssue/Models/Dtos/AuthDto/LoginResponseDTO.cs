namespace ReportingMaintenanceIssue.Models.Dtos.AuthDto
{
    public class LoginResponseDTO
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
        public DateTime ExpireAt { get; set; }
    }
}
