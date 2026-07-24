namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents an exchange and its current data.
/// </summary>
public class ExchangeData
{
	public string ExchangeId { get; set; } = string.Empty;
	public ExchangeLimits Limits { get; set; } = new();
	public OrderBook OrderBook { get; set; } = new();
}
