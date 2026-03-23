using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsTaskManagementApi.DTOs.Auth;
using OperationsTaskManagementApi.Services.Interfaces;

namespace OperationsTaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterRequestDto request)
        {
            var response = _authService.Register(request);
            return Ok(response);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto request)
        {
            var response = _authService.Login(request);
            return Ok(response);
        }
    }
}