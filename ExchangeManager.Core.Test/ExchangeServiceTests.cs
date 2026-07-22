using ExchangeManager.Core.Enums;
using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services;
using ExchangeManager.Core.Services.Interfaces;
using ExchangeManager.Core.Validation.Interfaces;
using Moq;

namespace ExchangeManager.Core.Test;

public class ExchangeServiceTests
{
	private readonly Mock<IExchangeDataStorage> _storageMock = new(MockBehavior.Strict);
	private readonly Mock<IExchangeValidationService> _validationServiceMock = new(MockBehavior.Strict);
	private readonly ExchangeService _service;
	private IReadOnlyList<ExchangeData> _exchanges = [];

	public ExchangeServiceTests()
	{
		_storageMock.SetupGet(storage => storage.Exchanges).Returns(() => _exchanges);
		_validationServiceMock
			.Setup(service => service.ValidateAsync(It.IsAny<ExchangeRequest>()))
			.Returns(Task.CompletedTask);
		_service = new ExchangeService(_storageMock.Object, _validationServiceMock.Object);
	}

	[Fact]
	public async Task MakeBestExchangeAsync_Buy_UsesLowestPricesAndRespectsBtcBalances()
	{
		// Arrange
		_exchanges =
		[
			CreateExchange("exchange-1", btcBalance: 2m, eurBalance: 0m, asks: [new() { Amount = 2m, Price = 100m }]),
			CreateExchange("exchange-2", btcBalance: 1m, eurBalance: 0m, asks: [new() { Amount = 2m, Price = 90m }])
		];
		var request = new ExchangeRequest { OperationType = OperationType.Buy, Amount = 2.5m };

		// Act
		var plan = await _service.MakeBestExchangeAsync(request);

		// Assert
		_validationServiceMock.Verify(service => service.ValidateAsync(request), Times.Once);
		Assert.Equal(240m, plan.TotalAmount);
		Assert.Collection(
			plan.Steps,
			step => AssertStep(step, OperationType.Buy, "exchange-2", 1m, 90m),
			step => AssertStep(step, OperationType.Buy, "exchange-1", 1.5m, 100m));
	}

	[Fact]
	public async Task MakeBestExchangeAsync_Sell_UsesHighestPricesAndRespectsEurBalances()
	{
		// Arrange
		_exchanges =
		[
			CreateExchange("exchange-1", btcBalance: 0m, eurBalance: 1_000m, bids: [new() { Amount = 2m, Price = 100m }]),
			CreateExchange("exchange-2", btcBalance: 0m, eurBalance: 110m, bids: [new() { Amount = 2m, Price = 110m }])
		];
		var request = new ExchangeRequest { OperationType = OperationType.Sell, Amount = 2m };

		// Act
		var plan = await _service.MakeBestExchangeAsync(request);

		// Assert
		_validationServiceMock.Verify(service => service.ValidateAsync(request), Times.Once);
		Assert.Equal(210m, plan.TotalAmount);
		Assert.Collection(
			plan.Steps,
			step => AssertStep(step, OperationType.Sell, "exchange-2", 1m, 110m),
			step => AssertStep(step, OperationType.Sell, "exchange-1", 1m, 100m));
	}

	[Fact]
	public async Task MakeBestExchangeAsync_Buy_DoesNotExceedExchangeBtcLimitAcrossOrders()
	{
		// Arrange
		_exchanges =
		[
			CreateExchange(
				"exchange-1",
				btcBalance: 1.5m,
				eurBalance: 0m,
				asks:
				[
					new() { Amount = 1m, Price = 90m },
					new() { Amount = 1m, Price = 100m }
				])
		];
		var request = new ExchangeRequest { OperationType = OperationType.Buy, Amount = 2m };

		// Act
		var plan = await _service.MakeBestExchangeAsync(request);

		// Assert
		Assert.Equal(140m, plan.TotalAmount);
		Assert.Equal(1.5m, plan.Steps.Sum(step => step.CurrencyAmount));
		Assert.Collection(
			plan.Steps,
			step => AssertStep(step, OperationType.Buy, "exchange-1", 1m, 90m),
			step => AssertStep(step, OperationType.Buy, "exchange-1", 0.5m, 100m));
	}

	[Fact]
	public async Task MakeBestExchangeAsync_Sell_DoesNotExceedExchangeEurLimitAcrossOrders()
	{
		// Arrange
		_exchanges =
		[
			CreateExchange(
				"exchange-1",
				btcBalance: 0m,
				eurBalance: 250m,
				bids:
				[
					new() { Amount = 2m, Price = 100m },
					new() { Amount = 2m, Price = 80m }
				])
		];
		var request = new ExchangeRequest { OperationType = OperationType.Sell, Amount = 4m };

		// Act
		var plan = await _service.MakeBestExchangeAsync(request);

		// Assert
		Assert.Equal(250m, plan.TotalAmount);
		Assert.Equal(2.625m, plan.Steps.Sum(step => step.CurrencyAmount));
		Assert.Collection(
			plan.Steps,
			step => AssertStep(step, OperationType.Sell, "exchange-1", 2m, 100m),
			step => AssertStep(step, OperationType.Sell, "exchange-1", 0.625m, 80m));
	}

	private static ExchangeData CreateExchange(
		string exchangeId,
		decimal btcBalance,
		decimal eurBalance,
		List<ExchangeOrder>? asks = null,
		List<ExchangeOrder>? bids = null)
	{
		return new ExchangeData
		{
			ExchangeId = exchangeId,
			Limits = new ExchangeLimits { BtcBalance = btcBalance, EurBalance = eurBalance },
			OrderBook = new OrderBook
			{
				Asks = asks ?? [],
				Bids = bids ?? []
			}
		};
	}

	private static void AssertStep(
		ExchangeStep step,
		OperationType operationType,
		string exchangeId,
		decimal currencyAmount,
		decimal price)
	{
		Assert.Equal(operationType, step.OperationType);
		Assert.Equal(exchangeId, step.ExchangeId);
		Assert.Equal(currencyAmount, step.CurrencyAmount);
		Assert.Equal(price, step.Price);
	}

}
