using ReportingMaintenanceIssue.Models.Dtos.UserDto;

namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync(); // Read All
        Task<UserDto> GetUserByIdAsync(string userId); // Read One
        Task<bool> UpdateUserAsync(UserUpdateDto request); // Update
        Task<bool> DeleteUserAsync(string userId); // Delete
        // Create ใช้ RegisterAsync ของ AuthService ได้เลย
    }
}
