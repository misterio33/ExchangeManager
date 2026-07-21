namespace ExchangeManager.Core.Models;

public class ExchangeConfig
{
	public string ExchangeId { get; set; } = string.Empty;
	public string OrderBookPath { get; set; } = string.Empty;
	public ExchangeLimits Limits { get; set; } = new();
}