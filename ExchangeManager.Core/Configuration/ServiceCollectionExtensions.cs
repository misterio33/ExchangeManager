using ExchangeManager.Core.Services;
using ExchangeManager.Core.Services.Interfaces;
using ExchangeManager.Core.Validation;
using ExchangeManager.Core.Validation.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

namespace ExchangeManager.Core.Configuration;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddBusinessLogicServices(this IServiceCollection services)
	{
		services.AddSingleton<IExchangeService, ExchangeService>();
		services.AddSingleton<IExchangeValidationService, ExchangeValidationService>();
		services.AddSingleton<IExchangeDataStorage, ExchangeDataStorage>();
		return services;
	}

	public static async Task LoadExchangeDataAsync(this IServiceProvider serviceProvider)
	{
		await serviceProvider.LoadExchangeDataAsync(GetDefaultExchangeConfigPath());
	}

	public static async Task LoadExchangeDataAsync(this IServiceProvider serviceProvider, string configPath)
	{
		var storage = serviceProvider.GetRequiredService<IExchangeDataStorage>();
		await storage.LoadAsync(configPath);
	}

	private static string GetDefaultExchangeConfigPath([CallerFilePath] string sourceFilePath = "")
	{
		var projectDirectory = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(sourceFilePath)!, ".."));
		return Path.Combine(projectDirectory, ExchangeDataPaths.DataDirectory, ExchangeDataPaths.ConfigFileName);
	}
}
