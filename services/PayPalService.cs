using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;

namespace project.Services
{
    public class PayPalService
    {
        private readonly HttpClient _httpClient;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _apiUrl;

        public PayPalService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _clientId = configuration["PayPal:ClientId"];
            _clientSecret = configuration["PayPal:ClientSecret"];
            _apiUrl = "https://api-m.sandbox.paypal.com";
        }
        public async Task<bool> VerifyPayment(string paymentId)
        {
            var accessToken = await GetAccessTokenAsync();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiUrl}/v1/payments/payment/{paymentId}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return false;

            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
            return jsonResponse.state == "approved";
        }

        public async Task<string> CreatePayPalPayment(decimal amount, string currency, string successUrl, string cancelUrl)
        {
            var accessToken = await GetAccessTokenAsync();

            var paymentRequest = new
            {
                intent = "sale",
                payer = new { payment_method = "paypal" },
                transactions = new[]
                {
                    new
                    {
                        amount = new { total = amount.ToString("F2"), currency = currency },
                        description = "Payment for Order"
                    }
                },
                redirect_urls = new { return_url = successUrl, cancel_url = cancelUrl }
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(paymentRequest), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiUrl}/v1/payments/payment");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = requestContent;

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"PayPal API Error: {responseContent}");

            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
            return jsonResponse.links[1].href;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var authToken = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiUrl}/v1/oauth2/token");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authToken);
            request.Content = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded");

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Failed to get PayPal Access Token: {responseContent}");

            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
            return jsonResponse.access_token;
        }
    }
}
