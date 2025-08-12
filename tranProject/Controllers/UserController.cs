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
    [AllowAnonymous]
    public class UserController(IUserService userService,IToken token) : ControllerBase
    {
        [HttpPost("AddUser")]
        public IActionResult AddUser(POSTUserDTO userDTO)
        {
            if (userDTO == null)
            {
                return BadRequest("User data is null");
            }
            userService.addUser(userDTO);
            var jwtToken = token.GenerateToken(userDTO,'u');
            return Ok(jwtToken);
        }
    }
}
