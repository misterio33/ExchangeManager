namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents an exchange's available currency balances.
/// </summary>
public class ExchangeLimits
{
	public decimal EurBalance { get; set; }
	public decimal BtcBalance { get; set; }
}