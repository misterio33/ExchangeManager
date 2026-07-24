using ExchangeManager.Core.Enums;
using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services.Interfaces;
using ExchangeManager.Core.Validation.Interfaces;

namespace ExchangeManager.Core.Services;

/// <inheritdoc />
public class ExchangeService(
	IExchangeDataStorage storage,
	IExchangeValidationService validationService) : IExchangeService
{
	/// <inheritdoc />
	public async Task<ExchangePlan> MakeBestExchangeAsync(ExchangeRequest request)
	{
		await validationService.ValidateAsync(request);

		var plan = new ExchangePlan();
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

		return plan;
	}
}
