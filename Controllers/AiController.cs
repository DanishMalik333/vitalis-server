using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Vitalis.Server.Services;

namespace Vitalis.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly AiService _aiService;

        public AiController(AiService aiService) => _aiService = aiService;

        [HttpPost("analyze-health")]
        public async Task<IActionResult> Analyze([FromBody] JsonElement healthData)
        {
            // Use a static variable or Cache to track the last request time
            // For local dev, a static variable is the easiest guard.
            if (LastRequestTime.AddSeconds(15) > DateTime.Now)
            {
                return StatusCode(429, new { suggestion = "Please wait a few seconds before generating another tip." });
            }

            var myPantry = new List<string> { "Chicken Breast", "Spinach", "Eggs", "Bell Peppers" };
            var advice = await _aiService.GetLifestyleAdvice(healthData, myPantry);

            LastRequestTime = DateTime.Now;
            return Ok(new { suggestion = advice });
        }

        private static DateTime LastRequestTime = DateTime.MinValue;
    }
}
