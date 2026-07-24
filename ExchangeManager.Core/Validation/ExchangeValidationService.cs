using ExchangeManager.Core.Models;
using ExchangeManager.Core.Validation.Interfaces;

namespace ExchangeManager.Core.Validation;

/// <inheritdoc />
public class ExchangeValidationService : IExchangeValidationService
{
	/// <inheritdoc />
	public Task ValidateAsync(ExchangeRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);

		if (request.Amount <= 0)
		{
			throw new ArgumentOutOfRangeException(
				nameof(request.Amount),
				request.Amount,
				"Exchange amount must be greater than zero.");
		}

		if (!Enum.IsDefined(request.OperationType))
		{
			throw new ArgumentOutOfRangeException(
				nameof(request.OperationType),
				request.OperationType,
				"Unsupported exchange operation type.");
		}

		return Task.CompletedTask;
	}
}
