using ExchangeManager.Core.Models;

namespace ExchangeManager.Core.Services.Interfaces;

public interface IExchangeService
{
	Task<ExchangePlan> MakeBestExchangeAsync(ExchangeRequest request);
}
