namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents the bid and ask orders for an exchange.
/// </summary>
public class OrderBook
{
	public DateTimeOffset AcqTime { get; set; }
	public List<ExchangeOrder> Bids { get; set; } = [];
	public List<ExchangeOrder> Asks { get; set; } = [];
}