namespace ExchangeManager.Core.Models;

public sealed class OrderBook
{
	public DateTimeOffset AcqTime { get; set; }
	public List<ExchangeOrder> Bids { get; set; } = [];
	public List<ExchangeOrder> Asks { get; set; } = [];
}