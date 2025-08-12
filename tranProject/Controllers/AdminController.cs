using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using tranProject.BusinessLL.JWT;
using tranProject.Interfaces.IService;
using tranProject.Models.DTOs;

namespace tranProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IAdminService adminService,IToken token) : ControllerBase
    {
        [HttpPost("AddAdmin")]
        [AllowAnonymous]
        public IActionResult AddAdmin(POSTUserDTO admin)
        {
            if (admin == null)
            {
                return BadRequest("Admin data is null");
            }
            try
            {
                adminService.AddAdmin(admin);
                var tokenString = token.GenerateToken(admin, 'a');
                return Ok(tokenString);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error adding admin: {ex.Message}");
            }
        }
    }
}
