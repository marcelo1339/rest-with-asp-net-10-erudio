using Microsoft.AspNetCore.Mvc;


namespace RestWithASPNET10Erudio.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TestLogsController: ControllerBase
{
    private readonly ILogger<TestLogsController> _logger;
    public TestLogsController(ILogger<TestLogsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult LogTest()
    {
        _logger.LogTrace("TRACE message");
        _logger.LogDebug("DEBUG message");
        _logger.LogInformation("INFORMATION message");
        _logger.LogWarning("WARNING message");
        _logger.LogError("ERROR message");
        _logger.LogCritical("CRITICAL message");

        return Ok("Mensagens geradas");
    }
}
