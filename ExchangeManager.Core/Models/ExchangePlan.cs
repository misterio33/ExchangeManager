namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents a plan for fulfilling an exchange request.
/// </summary>
public class ExchangePlan
{
	public List<ExchangeStep> Steps { get; set; } = [];
	public decimal TotalAmount { get; set; }
}
