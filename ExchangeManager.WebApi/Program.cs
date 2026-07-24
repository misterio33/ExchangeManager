using ExchangeManager.Core.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBusinessLogicServices();

var app = builder.Build();

var exchangeConfigPath = Path.Combine(
	app.Environment.ContentRootPath,
	ExchangeDataPaths.DataDirectory,
	ExchangeDataPaths.ConfigFileName);

await app.Services.LoadExchangeDataAsync(exchangeConfigPath);

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
