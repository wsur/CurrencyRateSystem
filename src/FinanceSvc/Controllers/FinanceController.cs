using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinanceSvc.Services;

namespace FinanceSvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public FinanceController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [Authorize]
    [HttpGet("user-currencies")]
    public async Task<ActionResult> GetUserCurrencies()
    {
        var userIdClaim = User.FindFirst("userId")?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized();
        }

        var result = await _financeService.GetUserCurrenciesAsync(userId);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("currencies")]
    public async Task<ActionResult> GetAllCurrencies()
    {
        var currencies = await _financeService.GetAllCurrenciesAsync();
        return Ok(currencies);
    }
} 