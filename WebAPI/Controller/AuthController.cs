
using Application.DTOs.AuthDTOs;
using Application.InterfacesService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO register)
    {
        var res = await _authService.RegisterAsync(register);

        return StatusCode((int)res.StatusCode, res);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO login)
    {
        var res = await _authService.LoginAsync(login);

        return StatusCode((int)res.StatusCode, res);
    }
}
