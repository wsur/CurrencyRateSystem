using Common.Data;
using Common.DTOs;
using Common.Services;
using Microsoft.EntityFrameworkCore;
using UserSvc.Services;
using Xunit;

namespace UserSvc.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        var request = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };

        // Act
        var result = await userService.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("testuser", result.User.Name);
        Assert.Empty(result.User.FavoriteCurrencies);

        var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Name == "testuser");
        Assert.NotNull(savedUser);
        Assert.True(BCrypt.Net.BCrypt.Verify("password123", savedUser.PasswordHash));
    }

    [Fact]
    public async Task RegisterAsync_WithExistingUser_ShouldThrowException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        var request = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };

        await userService.RegisterAsync(request);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            userService.RegisterAsync(request));
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        var registerRequest = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };

        await userService.RegisterAsync(registerRequest);

        var loginRequest = new LoginUserDto
        {
            Name = "testuser",
            Password = "password123"
        };

        // Act
        var result = await userService.LoginAsync(loginRequest);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("testuser", result.User.Name);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ShouldThrowException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        var loginRequest = new LoginUserDto
        {
            Name = "nonexistent",
            Password = "wrongpassword"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            userService.LoginAsync(loginRequest));
    }

    [Fact]
    public async Task AddFavoriteCurrencyAsync_WithValidData_ShouldAddCurrency()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        // Create user
        var registerRequest = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };
        var registerResult = await userService.RegisterAsync(registerRequest);

        // Create currency
        var currency = new Common.Models.Currency
        {
            Name = "USD",
            Rate = 75.5m
        };
        context.Currencies.Add(currency);
        await context.SaveChangesAsync();

        // Act
        var result = await userService.AddFavoriteCurrencyAsync(registerResult.User.Id, "USD");

        // Assert
        Assert.True(result);

        var user = await userService.GetUserByIdAsync(registerResult.User.Id);
        Assert.NotNull(user);
        Assert.Contains("USD", user.FavoriteCurrencies);
    }

    [Fact]
    public async Task RemoveFavoriteCurrencyAsync_WithValidData_ShouldRemoveCurrency()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        // Create user
        var registerRequest = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };
        var registerResult = await userService.RegisterAsync(registerRequest);

        // Create currency
        var currency = new Common.Models.Currency
        {
            Name = "USD",
            Rate = 75.5m
        };
        context.Currencies.Add(currency);
        await context.SaveChangesAsync();

        // Add favorite first
        await userService.AddFavoriteCurrencyAsync(registerResult.User.Id, "USD");

        // Act
        var result = await userService.RemoveFavoriteCurrencyAsync(registerResult.User.Id, "USD");

        // Assert
        Assert.True(result);

        var user = await userService.GetUserByIdAsync(registerResult.User.Id);
        Assert.NotNull(user);
        Assert.DoesNotContain("USD", user.FavoriteCurrencies);
    }

    [Fact]
    public async Task GetUserByIdAsync_WithValidId_ShouldReturnUser()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        var registerRequest = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };
        var registerResult = await userService.RegisterAsync(registerRequest);

        // Act
        var user = await userService.GetUserByIdAsync(registerResult.User.Id);

        // Assert
        Assert.NotNull(user);
        Assert.Equal("testuser", user.Name);
        Assert.Equal(registerResult.User.Id, user.Id);
    }

    [Fact]
    public async Task GetUserByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        // Act
        var user = await userService.GetUserByIdAsync(999);

        // Assert
        Assert.Null(user);
    }

    [Fact]
    public async Task JwtToken_ShouldBeValidAndContainUserInfo()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var jwtService = new JwtService("test-secret-key-with-at-least-32-characters", "test-issuer", "test-audience");
        var userService = new UserService(context, jwtService);

        var registerRequest = new RegisterUserDto
        {
            Name = "testuser",
            Password = "password123"
        };

        // Act
        var result = await userService.RegisterAsync(registerRequest);

        // Assert
        Assert.NotNull(result.Token);
        
        // Validate token
        var principal = jwtService.ValidateToken(result.Token);
        Assert.NotNull(principal);
        
        var userIdClaim = principal.FindFirst("userId")?.Value;
        var userNameClaim = principal.FindFirst("userName")?.Value;
        
        Assert.NotNull(userIdClaim);
        Assert.NotNull(userNameClaim);
        Assert.Equal("testuser", userNameClaim);
        
        // Extract user ID from token
        var userIdFromToken = jwtService.GetUserIdFromToken(result.Token);
        Assert.NotNull(userIdFromToken);
        Assert.Equal(result.User.Id, userIdFromToken.Value);
    }
} 