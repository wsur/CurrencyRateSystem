using System.Security.Claims;

namespace Common.Services;

public interface IJwtService
{
    string GenerateToken(int userId, string userName);
    ClaimsPrincipal? ValidateToken(string token);
    int? GetUserIdFromToken(string token);
} 