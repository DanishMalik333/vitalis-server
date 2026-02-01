using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace Vitalis.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet("steps")]
        public async Task<IActionResult> GetTodaySteps()
        {
            var accessToken = await HttpContext.GetTokenAsync("access_token");

            if (string.IsNullOrEmpty(accessToken))
            {
                // No token available for the current user
                return Unauthorized(new { error = "No access token. Authenticate with Fitbit first." });
            }

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Fitbit API endpoint for steps
            var response = await client.GetAsync("https://api.fitbit.com/1/user/-/activities/date/today.json");
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // Return the Fitbit status code and body so caller can see the error
                return StatusCode((int)response.StatusCode, content);
            }

            return Ok(content);
        }
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Fitbit Profile includes height/weight
            var response = await client.GetAsync("https://api.fitbit.com/1/user/-/profile.json");
            var content = await response.Content.ReadAsStringAsync();
            return Ok(content);
        }

        [HttpGet("today-summary")]
        public async Task<IActionResult> GetTodaySummary()
        {
            var accessToken = await HttpContext.GetTokenAsync("access_token");

            // THE FIX: Format today's date as yyyy-MM-dd
            string todayDate = DateTime.Now.ToString("yyyy-MM-dd");

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Use the dynamic date in the URL
            var response = await client.GetAsync($"https://api.fitbit.com/1/user/-/activities/date/{todayDate}.json");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, errorContent);
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            return Ok(jsonContent);
        }

        [HttpGet("dashboard-data")]
        public async Task<IActionResult> GetDashboardData()
        {
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            string todayDate = DateTime.Now.ToString("yyyy-MM-dd");

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // 1. Fetch Activity Summary
            var activityTask = client.GetAsync($"https://api.fitbit.com/1/user/-/activities/date/{todayDate}.json");

            // 2. Fetch User Profile (for Weight and Height)
            var profileTask = client.GetAsync("https://api.fitbit.com/1/user/-/profile.json");

            // Wait for both to finish in parallel
            await Task.WhenAll(activityTask, profileTask);

            var activityContent = await activityTask.Result.Content.ReadAsStringAsync();
            var profileContent = await profileTask.Result.Content.ReadAsStringAsync();

            // Parse into JObjects to merge them (requires Newtonsoft.Json or System.Text.Json)
            var activityJson = System.Text.Json.JsonSerializer.Deserialize<dynamic>(activityContent);
            var profileJson = System.Text.Json.JsonSerializer.Deserialize<dynamic>(profileContent);

            return Ok(new
            {
                summary = activityJson.GetProperty("summary"),
                goals = activityJson.GetProperty("goals"),
                user = profileJson.GetProperty("user") // This contains weight and height
            });
        }
    }
}
