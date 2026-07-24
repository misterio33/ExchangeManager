using System.Text.Json;
using System.Text.Json.Serialization;
using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services.Interfaces;

namespace ExchangeManager.Core.Services;

/// <inheritdoc />
public class ExchangeDataStorage : IExchangeDataStorage
{
	private readonly List<ExchangeData> _exchanges = [];
	private readonly JsonSerializerOptions _jsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
		Converters = { new JsonStringEnumConverter() }
	};

	/// <inheritdoc />
	public IReadOnlyList<ExchangeData> Exchanges => _exchanges;

	/// <inheritdoc />
	public async Task LoadAsync(string exchangesConfigPath)
	{
		var configJson = await File.ReadAllTextAsync(exchangesConfigPath);
		var exchangeConfigs = JsonSerializer.Deserialize<List<ExchangeConfig>>(configJson, _jsonOptions) ?? [];
		var configDirectory = Path.GetDirectoryName(Path.GetFullPath(exchangesConfigPath)) ?? string.Empty;

		_exchanges.Clear();

		foreach (var exchangeConfig in exchangeConfigs)
		{
			var orderBookPath = Path.Combine(configDirectory, exchangeConfig.OrderBookPath);
			var orderBook = await LoadOrderBookAsync(orderBookPath);

			_exchanges.Add(new ExchangeData
			{
				ExchangeId = exchangeConfig.ExchangeId,
				Limits = exchangeConfig.Limits,
				OrderBook = orderBook
			});
		}
	}

	private async Task<OrderBook> LoadOrderBookAsync(string orderBookPath)
	{
		var json = await File.ReadAllTextAsync(orderBookPath);
		using var document = JsonDocument.Parse(json);
		var root = document.RootElement;

		return new OrderBook
		{
			AcqTime = root.GetProperty("AcqTime").GetDateTimeOffset(),
			Bids = ReadOrders(root.GetProperty("Bids")),
			Asks = ReadOrders(root.GetProperty("Asks"))
		};
	}

	private List<ExchangeOrder> ReadOrders(JsonElement elements)
	{
		var orders = new List<ExchangeOrder>();

		foreach (var element in elements.EnumerateArray())
		{
			var order = element.GetProperty("Order").Deserialize<ExchangeOrder>(_jsonOptions);
			if (order is not null)
			{
				orders.Add(order);
			}
		}

		return orders;
	}
}
