namespace Common.DTOs;

public class CurrencyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
}

public class UserCurrenciesResponseDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public List<CurrencyDto> FavoriteCurrencies { get; set; } = new();
} 