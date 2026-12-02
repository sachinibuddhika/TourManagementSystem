using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourManagementSystem.Application;
using TourManagementSystem.Application.DTOs.AuthDTO;
using TourManagementSystem.Application.DTOs.UserDTO;

namespace TourManagementSystem.API
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDTO>> RegisterUser(RegisterDTO registerDTO)
        {
            try
            {
                var userResponse = await _authService.RegisterUser(registerDTO);
                return Ok(userResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDTO>> LoginUser(LoginDTO loginDTO)
        {
            var authResponse = await _authService.LoginUser(loginDTO);
            if (authResponse == null)
            {
                return Unauthorized("Invalid username or password");
            }
            return Ok(authResponse);
        }
    }
}
