using ExchangeManager.Core.Enums;

namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents a requested currency exchange operation.
/// </summary>
public class ExchangeRequest
{
	public OperationType OperationType { get; set; }
	public decimal Amount { get; set; }
}
