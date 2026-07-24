using ExchangeManager.Core.Enums;

namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents a single operation within an exchange plan.
/// </summary>
public class ExchangeStep
{
	public OperationType OperationType { get; set; }
	public string ExchangeId { get; set; } = string.Empty;
	public decimal CurrencyAmount { get; set; }
	public decimal Price { get; set; }
	public decimal TotalAmount => CurrencyAmount * Price;
}
