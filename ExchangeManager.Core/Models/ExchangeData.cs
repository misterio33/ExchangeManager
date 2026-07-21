namespace ExchangeManager.Core.Models;

public class ExchangeData
{
	public string ExchangeId { get; set; } = string.Empty;
	public ExchangeLimits Limits { get; set; } = new();
	public OrderBook OrderBook { get; set; } = new();
}
