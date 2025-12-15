using ReportingMaintenanceIssue.Models.Dtos;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> LoginAsync(LoginRequestDTO loginRequest);
        Task<bool> RegisterAsync(RegisterRequestDTO registerRequest);
    }
}
