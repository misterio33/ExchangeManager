using ExchangeManager.Core.Enums;
using ExchangeManager.Core.Models;

namespace ExchangeManager.ConsoleApp.Helper;

public static class ConsoleHelper
{
	public static ExchangeRequest ReadExchangeRequest()
	{
		OperationType operationType;
		do
		{
			Console.Write("Operation (Buy/Sell): ");
		}
		while (!Enum.TryParse(Console.ReadLine(), true, out operationType));

		decimal amount;
		do
		{
			Console.Write("BTC amount: ");
		}
		while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0);

		return new ExchangeRequest
		{
			OperationType = operationType,
			Amount = amount
		};
	}

	public static void DisplayExchangePlan(ExchangeRequest request, ExchangePlan plan)
	{
		Console.WriteLine();
		Console.WriteLine($"Exchange plan: {request.OperationType} {request.Amount} BTC");
		for (var index = 0; index < plan.Steps.Count; index++)
		{
			var step = plan.Steps[index];
			Console.WriteLine(
				$"Step {index + 1}: {step.OperationType} {step.CurrencyAmount} BTC " +
				$"at {step.Price} EUR on {step.ExchangeId} = {step.TotalAmount} EUR");
		}

		Console.WriteLine($"Fulfilled amount: {plan.Steps.Sum(step => step.CurrencyAmount)} BTC");
		Console.WriteLine($"Total amount: {plan.TotalAmount} EUR");
	}
}
