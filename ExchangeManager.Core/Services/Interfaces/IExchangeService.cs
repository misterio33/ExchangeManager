using ExchangeManager.Core.Models;

namespace ExchangeManager.Core.Services.Interfaces;

/// <summary>
/// Calculates exchange plans for requested operations.
/// </summary>
public interface IExchangeService
{
	/// <summary>
	/// Creates the optimal plan for an exchange request.
	/// </summary>
	/// <param name="request">The exchange request to fulfill.</param>
	/// <returns>A task that returns the calculated exchange plan.</returns>
	Task<ExchangePlan> MakeBestExchangeAsync(ExchangeRequest request);
}
