namespace ExchangeManager.Core.Models;

/// <summary>
/// Defines the configuration for an exchange.
/// </summary>
public class ExchangeConfig
{
	public string ExchangeId { get; set; } = string.Empty;
	public string OrderBookPath { get; set; } = string.Empty;
	public ExchangeLimits Limits { get; set; } = new();
}