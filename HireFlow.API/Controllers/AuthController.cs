using HireFlow.BLL.Repository.Auth;
using HireFlow.Common.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<AuthResponseDTO> Login(LoginRequestDTO request)
    {
        var response = _authService.Login(request);
        if (!response.Success)
        {
            return Unauthorized(new { message = response.Error });
        }

        return Ok(response);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public ActionResult<AuthResponseDTO> Register(RegisterRequestDTO request)
    {
        var response = _authService.Register(request);
        if (!response.Success)
        {
            return BadRequest(new { message = response.Error });
        }

        return Ok(response);
    }
}
