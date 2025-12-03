using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Udemy.Application.Dtos.UserDto;
using Udemy.Application.Interfaces;
using Udemy.Application.Services;
using Udemy.Domain.Entities;

namespace Udemy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
      
        public IAccountService accountService;
        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }


        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto registerDto)
        {
            if (registerDto == null)
                return BadRequest("user == null");
            if (!ModelState.IsValid)
                return BadRequest("ModelState invalid");

            var result = await accountService.Register(registerDto);

            if(!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var result = await accountService.Login(dto, ip);

            if (!result.IsSuccess)
                return BadRequest(result.Errors);
            return Ok(result.Value); 
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var result = await accountService.RefreshToken(dto.Token, ip);

            if (!result.IsSuccess)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }


    }
}
