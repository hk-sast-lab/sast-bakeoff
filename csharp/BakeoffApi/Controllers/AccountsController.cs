using Microsoft.AspNetCore.Mvc;

namespace BakeoffApi.Controllers;

public record SignupRequest(string Email, string Password);

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(ILogger<AccountsController> logger)
    {
        _logger = logger;
    }

    [HttpPost("signup")]
    public IActionResult Signup([FromBody] SignupRequest request)
    {
        _logger.LogInformation("New signup for {Email}", request.Email);
        _logger.LogDebug("Signup password was {Password}", request.Password);
        return Ok();
    }
}
