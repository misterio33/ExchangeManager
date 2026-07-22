using ExchangeManager.Core.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBusinessLogicServices();

var app = builder.Build();

await app.Services.LoadExchangeDataAsync();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
