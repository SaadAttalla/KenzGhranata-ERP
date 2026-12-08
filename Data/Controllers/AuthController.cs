
using KenzGhranata.API.DTOs;
using KenzGhranata.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace KenzGhranata.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = await _authService.Register(dto);

        if (user == null)
            return BadRequest("Email already exists");

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _authService.Login(dto);

        if (user == null)
            return Unauthorized("Invalid email or password");

        return Ok(new
        {
            message = "Login successful",
            user.Id,
            user.FullName,
            role = user.Role?.Name
        });
    }
}