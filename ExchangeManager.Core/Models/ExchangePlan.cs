namespace ExchangeManager.Core.Models;

public class ExchangePlan
{
	public List<ExchangeStep> Steps { get; set; } = [];
	public decimal TotalAmount { get; set; }
}
