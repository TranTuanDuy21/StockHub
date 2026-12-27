using Microsoft.AspNetCore.Mvc;

namespace StockHub.API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            service = "StockHub API",
            status = "Healthy",
            message = "StockHub API is running successfully.",
            timestamp = DateTimeOffset.UtcNow
        });
    }
}