using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace project.Services
{
    public class ChatbotService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

            public ChatbotService(HttpClient httpClient, IConfiguration config)
            {
                _httpClient = httpClient;
                _config = config;
            }
      
        public async Task<string> GetChatbotResponse(string userMessage)
        {
            var apiKey = _config["OpenRouter:ApiKey"]; // Add this key in appsettings
            if (string.IsNullOrEmpty(apiKey))
                return "API key is missing.";

            var endpoint = "https://openrouter.ai/api/v1/chat/completions";

            var requestBody = new
            {
                model = "openai/gpt-3.5-turbo", // Free-ish model
                messages = new[]
                {
            new { role = "system", content = "You are a helpful customer service assistant." },
            new { role = "user", content = userMessage }
        }
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Headers.Add("HTTP-Referer", "https://yourdomain.com"); // Required
            request.Headers.Add("X-Title", "YourAppName");

            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return $"OpenRouter Error: {response.StatusCode} - {responseBody}";

            dynamic result = JsonConvert.DeserializeObject(responseBody);
            return result?.choices?[0]?.message?.content?.ToString() ?? "No response received.";
        }


    }

}