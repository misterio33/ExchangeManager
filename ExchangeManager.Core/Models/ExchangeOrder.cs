using System.Text.Json.Serialization;
using ExchangeManager.Core.Enums;

namespace ExchangeManager.Core.Models;

/// <summary>
/// Represents an order in an exchange order book.
/// </summary>
public class ExchangeOrder
{
	public string? Id { get; set; }
	public DateTime Time { get; set; }
	[JsonPropertyName("Type")]
	public OperationType OperationType { get; set; }
	public string Kind { get; set; } = string.Empty;
	public decimal Amount { get; set; }
	public decimal Price { get; set; }
}