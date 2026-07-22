using ExchangeManager.Core.Models;
using ExchangeManager.Core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeManager.WebApi.Controllers;

[ApiController]
[Route("api/exchange")]
public class ExchangeController(IExchangeService exchangeService) : ControllerBase
{
	[HttpPost("best")]
	[ProducesResponseType<ExchangePlan>(StatusCodes.Status200OK)]
	public async Task<ActionResult<ExchangePlan>> MakeBestExchangeAsync(ExchangeRequest request)
	{
		var plan = await exchangeService.MakeBestExchangeAsync(request);
		return Ok(plan);
	}
}
