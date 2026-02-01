using System.Text;
using System.Text.Json;

namespace Vitalis.Server.Services
{
    public class AiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string GeminiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent";

        public AiService(HttpClient httpClient, IConfiguration config) { 
            _httpClient = httpClient;
            _apiKey = config["Gemini:ApiKey"] ?? throw new ArgumentNullException("Gemini API Key missing");
        }

        public async Task<string> GetLifestyleAdvice(JsonElement healthData, List<string> pantry)
        {
            // 1. Correctly traverse the JSON tree based on your debugger info
            var summary = healthData.GetProperty("summary");
            var steps = summary.GetProperty("steps").GetInt32();

            var user = healthData.GetProperty("user");
            var bmi = CalculateBmi(user); // Pass only the user section to BMI helper

            var ingredients = string.Join(", ", pantry);
            var currentTime = DateTime.Now.ToString("HH:mm");

            // 2. THE ENHANCED PROMPT: Including Time Awareness
            var prompt = $@"
            You are 'Vitalis AI', a professional health coach. 
            Current Local Time: {currentTime}
            
            USER STATS:
            - Today's Steps: {steps}
            - Current BMI: {bmi}
            - Ingredients in Pantry: {ingredients}

            TASK:
            1. Evaluate activity: If steps are low but it is early morning, be encouraging. If it's late, suggest a quick evening activity.
            2. Meal Suggestion: Use ONLY the pantry ingredients. Adjust portion/type based on BMI ({bmi}).
            3. Tone: Data-driven, concise, and professional.
            Max length: 3 sentences.";

            return await CallLlmApi(prompt);
        }

        private DateTime _lastCall = DateTime.MinValue;

        public async Task<string> CallLlmApi(string prompt)
        {
            // ARCHITECT'S GUARD: Manual Rate Limiting
            // If we called the AI less than 10 seconds ago, block the call locally 
            // to save your API quota and avoid the 429.
            if ((DateTime.Now - _lastCall).TotalSeconds < 10)
            {
                return "Thinking... Please wait a few seconds before requesting a new tip.";
            }

            _lastCall = DateTime.Now;

            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } },
                // Lowering safety settings can sometimes speed up processing
                safetySettings = new[] {
            new { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_NONE" }
        }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{GeminiUrl}?key={_apiKey}", content);

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                return "The AI Coach is taking a breather. Try again in a minute.";
            }

            if (!response.IsSuccessStatusCode) return "AI Service currently unavailable.";

            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            return doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString()?.Trim() ?? "No advice available.";
        }

        private double CalculateBmi(JsonElement user)
        {
            try
            {
                // Extract from 'user' element as seen in your debugger
                double weight = user.GetProperty("weight").GetDouble();
                double heightM = user.GetProperty("height").GetDouble() / 100;
                return Math.Round(weight / (heightM * heightM), 1);
            }
            catch { return 0; }
        }
    }
}
