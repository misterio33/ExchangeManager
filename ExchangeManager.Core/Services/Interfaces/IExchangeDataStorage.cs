using ExchangeManager.Core.Models;

namespace ExchangeManager.Core.Services.Interfaces;

public interface IExchangeDataStorage
{
	IReadOnlyList<ExchangeData> Exchanges { get; }
	Task LoadAsync(string exchangesConfigPath);
}
