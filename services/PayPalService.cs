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
            _apiUrl = configuration["PayPal:ApiUrl"] ?? "https://api-m.sandbox.paypal.com";
        }

        public class PayPalPaymentResult
        {
            public string ApprovalUrl { get; set; }
            public string Token { get; set; }
            public string PaymentId { get; set; }
        }

        public async Task<PayPalPaymentResult> CreatePayPalPayment(decimal amount, string currency,
            string successUrl, string cancelUrl)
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

            var requestContent = new StringContent(JsonConvert.SerializeObject(paymentRequest),
                Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiUrl}/v1/payments/payment");
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = requestContent;

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"PayPal API Error: {responseContent}");

            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);

            string approvalUrl = null;
            string token = null;

            foreach (var link in jsonResponse.links)
            {
                if (link.rel == "approval_url")
                {
                    approvalUrl = link.href;

                    // استخراج التوكين من URL
                    var uri = new Uri(approvalUrl);
                    var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                    token = query["token"];  // ✅ استخراج التوكين الحقيقي من الرابط

                    break;
                }
            }

            if (approvalUrl == null)
                throw new Exception("Approval URL not found in PayPal response.");

            return new PayPalPaymentResult
            {
                ApprovalUrl = approvalUrl,
                Token = token,
                PaymentId = jsonResponse.id
            };
        }

        public async Task<bool> VerifyAndExecutePayment(string paymentId, string payerId)
        {
            var accessToken = await GetAccessTokenAsync();

            // تنفيذ الدفع
            var executeUrl = $"{_apiUrl}/v1/payments/payment/{paymentId}/execute";
            var executeRequest = new
            {
                payer_id = payerId
            };

            var executeContent = new StringContent(JsonConvert.SerializeObject(executeRequest),
                Encoding.UTF8, "application/json");

            using var executeHttpRequest = new HttpRequestMessage(HttpMethod.Post, executeUrl);
            executeHttpRequest.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            executeHttpRequest.Content = executeContent;

            var executeResponse = await _httpClient.SendAsync(executeHttpRequest);
            if (!executeResponse.IsSuccessStatusCode)
                return false;

            var executeResponseContent = await executeResponse.Content.ReadAsStringAsync();
            dynamic executeJsonResponse = JsonConvert.DeserializeObject(executeResponseContent);

            // التحقق من أن الحالة "approved"
            return executeJsonResponse.state == "approved";
        }

        public async Task<bool> ProcessRefund(string saleId, decimal? amount = null, string currency = "USD")
        {
            var accessToken = await GetAccessTokenAsync();

            // الحصول على تفاصيل المعاملة لمعرفة المبلغ المسترد
            var transactionDetails = await GetTransactionDetails(saleId, accessToken);
            if (transactionDetails == null)
                return false;

            var refundAmount = amount ?? transactionDetails.amount.total;

            var refundRequest = new
            {
                amount = new
                {
                    total = refundAmount.ToString("F2"),
                    currency = currency
                },
                description = "Refund for transaction"
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(refundRequest),
                Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_apiUrl}/v1/payments/sale/{saleId}/refund");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = requestContent;

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Refund failed: {errorContent}");
            }

            return true;
        }

        private async Task<dynamic> GetTransactionDetails(string transactionId, string accessToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_apiUrl}/v1/payments/sale/{transactionId}");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject(responseContent);
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var authToken = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiUrl}/v1/oauth2/token");
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authToken);
            request.Content = new StringContent("grant_type=client_credentials",
                Encoding.UTF8, "application/x-www-form-urlencoded");

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Failed to get PayPal Access Token: {responseContent}");

            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
            return jsonResponse.access_token;
        }

        public async Task<dynamic> GetPaymentDetails(string paymentId)
        {
            var accessToken = await GetAccessTokenAsync();

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_apiUrl}/v1/payments/payment/{paymentId}");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject(responseContent);
        }


        public class PaymentExecutionResult
        {
            public bool IsSuccess { get; set; }
            public string ErrorMessage { get; set; }
            public dynamic PaymentDetails { get; set; }
        }

        public async Task<PaymentExecutionResult> ExecutePayment(string paymentId, string payerId)
        {
            var accessToken = await GetAccessTokenAsync();

            var executeRequest = new
            {
                payer_id = payerId
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(executeRequest),
                Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_apiUrl}/v1/payments/payment/{paymentId}/execute");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = requestContent;

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new PaymentExecutionResult
                {
                    IsSuccess = false,
                    ErrorMessage = responseContent
                };
            }

            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);

            return new PaymentExecutionResult
            {
                IsSuccess = true,
                PaymentDetails = jsonResponse
            };
        }
    }
}