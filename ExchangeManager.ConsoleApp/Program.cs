namespace ExchangeManager.ConsoleApp;

using ExchangeManager.ConsoleApp.Helper;
using ExchangeManager.Core.Configuration;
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
		var request = ConsoleHelper.ReadExchangeRequest();
		var plan = await exchangeService.MakeBestExchangeAsync(request);
		ConsoleHelper.DisplayExchangePlan(request, plan);
	}
}
