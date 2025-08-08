using FinanceSvc.Grpc;
using FinanceSvc.Services;
using Common.Services;
using Grpc.Core;

namespace FinanceSvc.Grpc;

public class FinanceGrpcService : FinanceService.FinanceServiceBase
{
    private readonly IFinanceService _financeService;
    private readonly IJwtService _jwtService;

    public FinanceGrpcService(IFinanceService financeService, IJwtService jwtService)
    {
        ArgumentNullException.ThrowIfNull(financeService);
        ArgumentNullException.ThrowIfNull(jwtService);
        
        _financeService = financeService;
        _jwtService = jwtService;
    }

    public override async Task<GetUserCurrenciesResponse> GetUserCurrencies(
        GetUserCurrenciesRequest request, ServerCallContext context)
    {
        if (request is null)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Request cannot be null"));

        if (string.IsNullOrEmpty(request.Token))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Token cannot be null or empty"));

        var userId = _jwtService.GetUserIdFromToken(request.Token);
        if (!userId.HasValue)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid token"));
        }

        var result = await _financeService.GetUserCurrenciesAsync(userId.Value);
        if (result is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "User not found"));
        }

        var response = new GetUserCurrenciesResponse
        {
            UserId = result.UserId,
            UserName = result.UserName
        };

        response.Currencies.AddRange(result.FavoriteCurrencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Name = c.Name,
            Rate = (double)c.Rate
        }));

        return response;
    }

    public override async Task<GetAllCurrenciesResponse> GetAllCurrencies(
        GetAllCurrenciesRequest request, ServerCallContext context)
    {
        var currencies = await _financeService.GetAllCurrenciesAsync();

        var response = new GetAllCurrenciesResponse();
        response.Currencies.AddRange(currencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Name = c.Name,
            Rate = (double)c.Rate
        }));

        return response;
    }
} 