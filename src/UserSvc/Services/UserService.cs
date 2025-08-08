using Common.Data;
using Common.DTOs;
using Common.Models;
using Common.Services;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace UserSvc.Services;

public interface IUserService
{
    Task<LoginResponseDto> RegisterAsync(RegisterUserDto request);
    Task<LoginResponseDto> LoginAsync(LoginUserDto request);
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<bool> AddFavoriteCurrencyAsync(int userId, string currencyName);
    Task<bool> RemoveFavoriteCurrencyAsync(int userId, string currencyName);
}

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public UserService(ApplicationDbContext context, IJwtService jwtService)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(jwtService);
        
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto> RegisterAsync(RegisterUserDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Name cannot be null or empty", nameof(request.Name));

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password cannot be null or empty", nameof(request.Password));

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Name == request.Name);

        if (existingUser is not null)
        {
            throw new InvalidOperationException("User with this name already exists");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Name = request.Name,
            PasswordHash = passwordHash
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(user.Id, user.Name);

        return new LoginResponseDto
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                FavoriteCurrencies = new List<string>()
            }
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginUserDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Name cannot be null or empty", nameof(request.Name));

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password cannot be null or empty", nameof(request.Password));

        var user = await _context.Users
            .Include(u => u.Favorites)
            .FirstOrDefaultAsync(u => u.Name == request.Name);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid username or password");
        }

        var token = _jwtService.GenerateToken(user.Id, user.Name);

        return new LoginResponseDto
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                FavoriteCurrencies = user.Favorites.Select(c => c.Name).ToList()
            }
        };
    }

    public async Task<UserDto?> GetUserByIdAsync(int userId)
    {
        if (userId <= 0)
            return null;

        var user = await _context.Users
            .Include(u => u.Favorites)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null) return null;

        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            FavoriteCurrencies = user.Favorites.Select(c => c.Name).ToList()
        };
    }

    public async Task<bool> AddFavoriteCurrencyAsync(int userId, string currencyName)
    {
        if (userId <= 0)
            return false;

        if (string.IsNullOrWhiteSpace(currencyName))
            return false;

        var user = await _context.Users
            .Include(u => u.Favorites)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null) return false;

        var currency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.Name == currencyName);

        if (currency is null) return false;

        if (!user.Favorites.Any(c => c.Id == currency.Id))
        {
            user.Favorites.Add(currency);
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> RemoveFavoriteCurrencyAsync(int userId, string currencyName)
    {
        if (userId <= 0)
            return false;

        if (string.IsNullOrWhiteSpace(currencyName))
            return false;

        var user = await _context.Users
            .Include(u => u.Favorites)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null) return false;

        var currency = user.Favorites.FirstOrDefault(c => c.Name == currencyName);
        if (currency is not null)
        {
            user.Favorites.Remove(currency);
            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }
} 