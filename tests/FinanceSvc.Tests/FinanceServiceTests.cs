using Common.Data;
using Common.DTOs;
using Common.Models;
using FinanceSvc.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinanceSvc.Tests;

public class FinanceServiceTests
{
    [Fact]
    public async Task GetUserCurrenciesAsync_WithValidUser_ShouldReturnCurrencies()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var financeService = new FinanceService(context);

        // Create user
        var user = new User
        {
            Name = "testuser",
            PasswordHash = "hash"
        };
        context.Users.Add(user);

        // Create currencies
        var usd = new Currency { Name = "USD", Rate = 75.5m };
        var eur = new Currency { Name = "EUR", Rate = 85.2m };
        context.Currencies.AddRange(usd, eur);

        // Add favorites
        user.Favorites.Add(usd);
        user.Favorites.Add(eur);

        await context.SaveChangesAsync();

        // Act
        var result = await financeService.GetUserCurrenciesAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal("testuser", result.UserName);
        Assert.Equal(2, result.FavoriteCurrencies.Count);
        Assert.Contains(result.FavoriteCurrencies, c => c.Name == "USD");
        Assert.Contains(result.FavoriteCurrencies, c => c.Name == "EUR");
    }

    [Fact]
    public async Task GetUserCurrenciesAsync_WithNonExistentUser_ShouldReturnNull()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var financeService = new FinanceService(context);

        // Act
        var result = await financeService.GetUserCurrenciesAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllCurrenciesAsync_ShouldReturnAllCurrencies()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var financeService = new FinanceService(context);

        var currencies = new List<Currency>
        {
            new Currency { Name = "USD", Rate = 75.5m },
            new Currency { Name = "EUR", Rate = 85.2m },
            new Currency { Name = "GBP", Rate = 95.8m }
        };

        context.Currencies.AddRange(currencies);
        await context.SaveChangesAsync();

        // Act
        var result = await financeService.GetAllCurrenciesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Contains(result, c => c.Name == "USD");
        Assert.Contains(result, c => c.Name == "EUR");
        Assert.Contains(result, c => c.Name == "GBP");
    }

    [Fact]
    public async Task GetAllCurrenciesAsync_WithNoCurrencies_ShouldReturnEmptyList()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        using var context = new ApplicationDbContext(options);
        var financeService = new FinanceService(context);

        // Act
        var result = await financeService.GetAllCurrenciesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
} 