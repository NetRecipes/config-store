using Dapr.Client;
using Microsoft.AspNetCore.Mvc;

namespace ServiceA.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConfigController(
    DaprClient daprClient,
    ILogger<ConfigController> logger) : ControllerBase
{
    [HttpGet("read")]
    public async Task<IActionResult> ReadConfig(string key)
    {
        var response = await daprClient.GetConfiguration("configstore", [key]);
        if (response.Items.Count == 0)
        {
            return NotFound();
        }

        var value = response.Items[key].Value;
        logger.LogInformation("Reading configuration for {Key}: {Value}", key, value);
        
        return Ok(value);
    }
}
