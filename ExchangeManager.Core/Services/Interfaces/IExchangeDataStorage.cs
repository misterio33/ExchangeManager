using ExchangeManager.Core.Models;

namespace ExchangeManager.Core.Services.Interfaces;

/// <summary>
/// Provides access to loaded exchange data.
/// </summary>
public interface IExchangeDataStorage
{
	/// <summary>
	/// Gets the loaded exchange data.
	/// </summary>
	IReadOnlyList<ExchangeData> Exchanges { get; }

	/// <summary>
	/// Loads exchange data from the specified configuration file.
	/// </summary>
	/// <param name="exchangesConfigPath">The path to the exchange configuration file.</param>
	/// <returns>A task that represents the asynchronous load operation.</returns>
	Task LoadAsync(string exchangesConfigPath);
}
