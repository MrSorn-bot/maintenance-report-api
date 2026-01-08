using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.AuthDto;
using ReportingMaintenanceIssue.Service.IService;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ReportingMaintenanceIssue.Service
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task<bool> RegisterAsync(RegisterRequestDTO request)
        {
            // สร้าง Role ถ้ายังไม่มี
            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(request.Role));
            }

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded) return false;

            await _userManager.AddToRoleAsync(user, request.Role);
            return true;
        }

        public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return new LoginResponseDTO
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }

            bool isValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isValid)
            {
                return new LoginResponseDTO
                {
                    IsSuccess = false,
                    Message = "Invalid password"
                };
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();

            // ==================  สร้าง JWT (แก้ไขเพิ่มชื่อ-นามสกุล) ==================
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["ApiSettings:Secret"]);
            var expireDays = Convert.ToDouble(_configuration["ApiSettings:ExpireDays"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role ?? ""),
                
                // ✅ เพิ่ม 2 บรรทัดนี้ครับ! เพื่อยัดชื่อลงใน Token
                new Claim("firstName", user.FirstName ?? ""),
                new Claim("lastName", user.LastName ?? "")
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(expireDays),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);
            // ==========================================================

            return new LoginResponseDTO
            {
                IsSuccess = true,
                Token = jwtToken,
                Role = role,
                ExpireAt = DateTime.UtcNow.AddDays(expireDays),
                Message = "Login success"
            };
        }
    }
}
