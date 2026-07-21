using ExchangeManager.Core.Enums;

namespace ExchangeManager.Core.Models;

public class ExchangeRequest
{
	public OperationType OperationType { get; set; }
	public decimal Amount { get; set; }
}
