using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserSvc.Services;
using Common.DTOs;
using System.Security.Claims;

namespace UserSvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<LoginResponseDto>> Register([FromBody] RegisterUserDto request)
    {
        try
        {
            var result = await _userService.RegisterAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginUserDto request)
    {
        try
        {
            var result = await _userService.LoginAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<UserDto>> GetProfile()
    {
        var userIdClaim = User.FindFirst("userId")?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized();
        }

        var user = await _userService.GetUserByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [Authorize]
    [HttpPost("favorites/{currencyName}")]
    public async Task<ActionResult> AddFavoriteCurrency(string currencyName)
    {
        var userIdClaim = User.FindFirst("userId")?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized();
        }

        var success = await _userService.AddFavoriteCurrencyAsync(userId, currencyName);
        if (!success)
        {
            return BadRequest(new { message = "Failed to add favorite currency" });
        }

        return Ok(new { message = "Currency added to favorites" });
    }

    [Authorize]
    [HttpDelete("favorites/{currencyName}")]
    public async Task<ActionResult> RemoveFavoriteCurrency(string currencyName)
    {
        var userIdClaim = User.FindFirst("userId")?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized();
        }

        var success = await _userService.RemoveFavoriteCurrencyAsync(userId, currencyName);
        if (!success)
        {
            return BadRequest(new { message = "Failed to remove favorite currency" });
        }

        return Ok(new { message = "Currency removed from favorites" });
    }
} 