namespace ExchangeManager.ConsoleApp;

using ExchangeManager.Core.Configuration;
using ExchangeManager.Core.Enums;
using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

internal class Program
{
	static async Task Main(string[] args)
	{
		var services = new ServiceCollection();
		services.AddBusinessLogicServices();

		using var serviceProvider = services.BuildServiceProvider();
		await serviceProvider.LoadExchangeDataAsync();

		var exchangeService = serviceProvider.GetRequiredService<IExchangeService>();

		var request = new ExchangeRequest
		{
			OperationType = OperationType.Buy,
			Amount = 1
		};

		var testCall = await exchangeService.MakeBestExchange(request);

		Console.WriteLine("Exchange service is ready.");
	}
}
