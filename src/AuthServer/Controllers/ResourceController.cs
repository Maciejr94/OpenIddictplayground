using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Validation.AspNetCore;

namespace AuthServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourceController : ControllerBase
{
    /// <summary>
    /// Returns basic user information extracted from the bearer token.
    /// Requires a valid access token issued by this authorization server.
    /// </summary>
    [HttpGet("userinfo")]
    [Authorize(AuthenticationSchemes = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)]
    public IActionResult GetUserInfo()
    {
        var subject = User.FindFirst(OpenIddictConstants.Claims.Subject)?.Value;
        var name = User.FindFirst(OpenIddictConstants.Claims.Name)?.Value;
        var email = User.FindFirst(OpenIddictConstants.Claims.Email)?.Value;

        return Ok(new { subject, name, email });
    }
}
