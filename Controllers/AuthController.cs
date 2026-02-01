using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Vitalis.Server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        [HttpGet("login-fitbit")]
        public IActionResult Login()
        {
            // This triggers the middleware we configured in Program.cs
            // It automatically handles PKCE, State, and the Scope parameter
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = "http://localhost:4200/dashboard"
            }, "Fitbit");
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            // Checks if the 'VitalisAuth' cookie is present and valid
            bool isAuthenticated = User.Identity?.IsAuthenticated ?? false;

            return Ok(new
            {
                isAuthenticated = isAuthenticated,
                user = User.Identity?.Name
            });
        }
    }
}
