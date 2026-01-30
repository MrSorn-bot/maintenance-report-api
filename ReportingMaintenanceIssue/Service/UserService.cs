using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.UserDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ================= GET ALL USERS =================
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                // ดึง Role ของแต่ละ User
                var roles = await _userManager.GetRolesAsync(user);

                userDtos.Add(new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = roles.FirstOrDefault() ?? SD.Role_Personnel
                });
            }

            return userDtos;
        }

        // ================= GET USER BY ID =================
        public async Task<UserDto> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = roles.FirstOrDefault() ?? SD.Role_Personnel
            };
        }

        // ================= UPDATE USER =================
        public async Task<bool> UpdateUserAsync(UserUpdateDto request)
        {
            var user = await _userManager.FindByIdAsync(request.Id);
            if (user == null) return false;

            // อัปเดตข้อมูลทั่วไป
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return false;

            // อัปเดต Role (ถ้ามีการส่ง Role มาเปลี่ยน)
            if (!string.IsNullOrEmpty(request.Role))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                var currentRole = currentRoles.FirstOrDefault();

                if (currentRole != request.Role)
                {
                    // สร้าง Role ใหม่ถ้ายังไม่มีในระบบ
                    if (!await _roleManager.RoleExistsAsync(request.Role))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(request.Role));
                    }

                    // ลบ Role เดิม และเพิ่ม Role ใหม่
                    if (currentRole != null)
                    {
                        await _userManager.RemoveFromRoleAsync(user, currentRole);
                    }
                    await _userManager.AddToRoleAsync(user, request.Role);
                }
            }

            return true;
        }

        // ================= DELETE USER =================
        public async Task<bool> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
    }
}