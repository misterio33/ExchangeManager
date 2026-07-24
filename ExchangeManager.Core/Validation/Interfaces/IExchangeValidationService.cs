using ExchangeManager.Core.Models;

namespace ExchangeManager.Core.Validation.Interfaces;

/// <summary>
/// Validates exchange requests.
/// </summary>
public interface IExchangeValidationService
{
	/// <summary>
	/// Validates an exchange request.
	/// </summary>
	/// <param name="request">The exchange request to validate.</param>
	/// <returns>A task that represents the validation operation.</returns>
	Task ValidateAsync(ExchangeRequest request);
}
