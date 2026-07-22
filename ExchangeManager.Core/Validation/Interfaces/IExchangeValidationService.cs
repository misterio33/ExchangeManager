using ExchangeManager.Core.Models;

namespace ExchangeManager.Core.Validation.Interfaces;

public interface IExchangeValidationService
{
	Task ValidateAsync(ExchangeRequest request);
}
