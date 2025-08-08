using Common.Data;
using Common.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Xml.Linq;

namespace BackgroundSvc.Services;

public class CurrencyUpdateService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CurrencyUpdateService> _logger;
    private readonly HttpClient _httpClient;
    private readonly TimeSpan _updateInterval = TimeSpan.FromMinutes(10);

    public CurrencyUpdateService(
        IServiceProvider serviceProvider,
        ILogger<CurrencyUpdateService> logger,
        HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(httpClient);
        
        _serviceProvider = serviceProvider;
        _logger = logger;
        _httpClient = httpClient;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await UpdateCurrencyRates();
                _logger.LogInformation("Currency rates updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating currency rates");
            }

            await Task.Delay(_updateInterval, stoppingToken);
        }
    }

    private async Task UpdateCurrencyRates()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            var xmlData = await _httpClient.GetStringAsync("http://www.cbr.ru/scripts/XML_daily.asp");
            if (string.IsNullOrEmpty(xmlData))
            {
                _logger.LogWarning("Received empty XML data from CBR");
                return;
            }

            var doc = XDocument.Parse(xmlData);

            var rates = doc.Descendants("Valute")
                .Select(v => new
                {
                    Name = v.Element("CharCode")?.Value,
                    Rate = v.Element("Value")?.Value
                })
                .Where(r => !string.IsNullOrEmpty(r.Name) && !string.IsNullOrEmpty(r.Rate))
                .ToList();

            foreach (var rate in rates)
            {
                if (decimal.TryParse(rate.Rate?.Replace(",", "."), out decimal rateValue))
                {
                    var currency = await context.Currencies
                        .FirstOrDefaultAsync(c => c.Name == rate.Name);

                    if (currency is not null)
                    {
                        currency.Rate = rateValue;
                    }
                    else
                    {
                        context.Currencies.Add(new Currency
                        {
                            Name = rate.Name!,
                            Rate = rateValue
                        });
                    }
                }
            }

            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update currency rates from CBR");
            throw;
        }
    }
} 