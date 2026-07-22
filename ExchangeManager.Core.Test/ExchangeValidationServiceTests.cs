using ExchangeManager.Core.Enums;
using ExchangeManager.Core.Models;
using ExchangeManager.Core.Validation;

namespace ExchangeManager.Core.Test;

public class ExchangeValidationServiceTests
{
	private readonly ExchangeValidationService _service;

	public ExchangeValidationServiceTests()
	{
		_service = new ExchangeValidationService();
	}

	[Fact]
	public async Task ValidateAsync_NullRequest_ThrowsArgumentNullException()
	{
		// Arrange
		// Act
		var exception = await Assert.ThrowsAsync<ArgumentNullException>(
			() => _service.ValidateAsync(null!));

		// Assert
		Assert.Equal("request", exception.ParamName);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	public async Task ValidateAsync_NonPositiveAmount_ThrowsArgumentOutOfRangeException(int amount)
	{
		// Arrange
		var request = new ExchangeRequest
		{
			OperationType = OperationType.Buy,
			Amount = amount
		};

		// Act
		var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
			() => _service.ValidateAsync(request));

		// Assert
		Assert.Equal("Amount", exception.ParamName);
		Assert.Equal((decimal)amount, exception.ActualValue);
	}

	[Fact]
	public async Task ValidateAsync_UnsupportedOperationType_ThrowsArgumentOutOfRangeException()
	{
		// Arrange
		var operationType = (OperationType)999;
		var request = new ExchangeRequest
		{
			OperationType = operationType,
			Amount = 1m
		};

		// Act
		var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
			() => _service.ValidateAsync(request));

		// Assert
		Assert.Equal("OperationType", exception.ParamName);
		Assert.Equal(operationType, exception.ActualValue);
	}

	[Theory]
	[InlineData(OperationType.Buy)]
	[InlineData(OperationType.Sell)]
	public async Task ValidateAsync_ValidRequest_DoesNotThrow(OperationType operationType)
	{
		// Arrange
		var request = new ExchangeRequest
		{
			OperationType = operationType,
			Amount = 1m
		};

		// Act
		var exception = await Record.ExceptionAsync(() => _service.ValidateAsync(request));

		// Assert
		Assert.Null(exception);
	}
}
