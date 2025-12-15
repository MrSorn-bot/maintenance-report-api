using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ReportingMaintenanceIssue.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class SecureTestController : ControllerBase
    {

        [HttpGet]
        public IActionResult SecureTests()
        {
            return Ok("ผ่านแล้ว 🎉 JWT ใช้งานได้");
        }
    }
}
