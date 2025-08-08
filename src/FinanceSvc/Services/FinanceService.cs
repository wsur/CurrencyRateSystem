using Common.Data;
using Common.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FinanceSvc.Services;

public interface IFinanceService
{
    Task<UserCurrenciesResponseDto?> GetUserCurrenciesAsync(int userId);
    Task<List<CurrencyDto>> GetAllCurrenciesAsync();
}

public class FinanceService : IFinanceService
{
    private readonly ApplicationDbContext _context;

    public FinanceService(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    public async Task<UserCurrenciesResponseDto?> GetUserCurrenciesAsync(int userId)
    {
        if (userId <= 0)
            return null;

        var user = await _context.Users
            .Include(u => u.Favorites)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null) return null;

        return new UserCurrenciesResponseDto
        {
            UserId = user.Id,
            UserName = user.Name,
            FavoriteCurrencies = user.Favorites.Select(c => new CurrencyDto
            {
                Id = c.Id,
                Name = c.Name,
                Rate = c.Rate
            }).ToList()
        };
    }

    public async Task<List<CurrencyDto>> GetAllCurrenciesAsync()
    {
        var currencies = await _context.Currencies
            .OrderBy(c => c.Name)
            .ToListAsync();

        return currencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Name = c.Name,
            Rate = c.Rate
        }).ToList();
    }
} 