using JWTDemoAPP.Application.Auth;
using Microsoft.AspNetCore.Mvc;

namespace JWTDemoAPP.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _auth.RegisterAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: result.Error?.Code, detail: result.Error?.Message);

        return Ok(result.Value);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _auth.LoginAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: result.Error?.Code, detail: result.Error?.Message);

        return Ok(result.Value);
    }
}

