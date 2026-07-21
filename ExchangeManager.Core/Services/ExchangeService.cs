using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services.Interfaces;

namespace ExchangeManager.Core.Services;

public class ExchangeService(IExchangeDataStorage storage) : IExchangeService
{
	public Task<ExchangePlan> MakeBestExchange(ExchangeRequest request)
	{
		var data = storage.Exchanges;
		return Task.FromResult(new ExchangePlan());
	}
}
