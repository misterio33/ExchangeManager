namespace ExchangeManager.Core.Models;

public class ExchangeOrder
{
	public string? Id { get; set; }
	public DateTime Time { get; set; }
	public string Type { get; set; } = string.Empty;
	public string Kind { get; set; } = string.Empty;
	public decimal Amount { get; set; }
	public decimal Price { get; set; }
}