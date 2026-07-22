using ExchangeManager.Core.Enums;
using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services.Interfaces;

namespace ExchangeManager.Core.Services;

public class ExchangeService(IExchangeDataStorage storage) : IExchangeService
{
	public Task<ExchangePlan> MakeBestExchange(ExchangeRequest request)
	{
		var plan = new ExchangePlan();
		if (request.Amount <= 0)
		{
			return Task.FromResult(plan);
		}

		var isBuy = request.OperationType == OperationType.Buy;
		var remainingAmount = request.Amount;
		var remainingBalances = storage.Exchanges.ToDictionary(
			exchange => exchange.ExchangeId,
			exchange => isBuy
				? exchange.Limits.BtcBalance
				: exchange.Limits.EurBalance);

		var orders = storage.Exchanges
			.SelectMany(exchange =>
				(isBuy
					? exchange.OrderBook.Asks
					: exchange.OrderBook.Bids)
				.Select(order => (Exchange: exchange, Order: order)))
			.Where(item => item.Order.Amount > 0 && item.Order.Price > 0);

		orders = isBuy
			? orders.OrderBy(item => item.Order.Price)
			: orders.OrderByDescending(item => item.Order.Price);

		foreach (var item in orders)
		{
			if (remainingAmount <= 0)
			{
				break;
			}

			var exchangeId = item.Exchange.ExchangeId;
			var availableAmount = isBuy
				? remainingBalances[exchangeId]
				: remainingBalances[exchangeId] / item.Order.Price;
			var amount = Math.Min(remainingAmount, Math.Min(item.Order.Amount, availableAmount));

			if (amount <= 0)
			{
				continue;
			}

			var totalAmount = amount * item.Order.Price;
			plan.Steps.Add(new ExchangeStep
			{
				OperationType = request.OperationType,
				ExchangeId = exchangeId,
				CurrencyAmount = amount,
				Price = item.Order.Price
			});

			plan.TotalAmount += totalAmount;
			remainingAmount -= amount;
			remainingBalances[exchangeId] -= isBuy ? amount : totalAmount;
		}

		return Task.FromResult(plan);
	}
}
