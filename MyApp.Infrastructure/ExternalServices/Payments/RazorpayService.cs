using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;

namespace MyApp.Infrastructure.ExternalServices.Payments
{
    public class RazorpayService : IRazorpayService
    {
        private static readonly HttpClient SharedHttpClient = new();
        private readonly RazorpaySettings _settings;
        private readonly ILogger<RazorpayService> _logger;

        public RazorpayService(
            IOptions<RazorpaySettings> options,
            ILogger<RazorpayService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        private bool HasLiveCredentials =>
            !string.IsNullOrWhiteSpace(_settings.KeyId) &&
            !string.IsNullOrWhiteSpace(_settings.KeySecret) &&
            !_settings.KeyId.Contains("YOUR_KEY_ID", StringComparison.OrdinalIgnoreCase) &&
            !_settings.KeySecret.Contains("YOUR_KEY_SECRET", StringComparison.OrdinalIgnoreCase);

        public async Task<RazorpayOrderCreateResult> CreateOrderAsync(
            decimal amountInRupees,
            string receiptNumber,
            CancellationToken cancellationToken = default)
        {
            long amountPaise = (long)Math.Round(amountInRupees * 100m, MidpointRounding.AwayFromZero);
            string currency = string.IsNullOrWhiteSpace(_settings.Currency) ? "INR" : _settings.Currency;

            if (!HasLiveCredentials)
            {
                _logger.LogWarning("Razorpay credentials are not configured in appsettings.json. Returning simulated Razorpay order.");
                string simOrderId = $"order_sim_{Guid.NewGuid():N}"[..24];
                return new RazorpayOrderCreateResult(simOrderId, amountPaise, currency, _settings.KeyId, IsSimulated: true);
            }

            string authBytes = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.KeyId}:{_settings.KeySecret}"));

            var payload = new
            {
                amount = amountPaise,
                currency,
                receipt = receiptNumber,
                payment_capture = 1
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authBytes);
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var response = await SharedHttpClient.SendAsync(request, cancellationToken);
            string raw = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Razorpay order creation failed: {Status} {Body}", response.StatusCode, raw);
                throw new AppException("Failed to initiate Razorpay payment order.", 502);
            }

            using var doc = JsonDocument.Parse(raw);
            string orderId = doc.RootElement.GetProperty("id").GetString()
                ?? throw new AppException("Invalid response from Razorpay.", 502);

            return new RazorpayOrderCreateResult(orderId, amountPaise, currency, _settings.KeyId, IsSimulated: false);
        }

        public bool VerifySignature(string razorpayOrderId, string razorpayPaymentId, string razorpaySignature)
        {
            if (!HasLiveCredentials && razorpayOrderId.StartsWith("order_sim_", StringComparison.Ordinal))
                return true;

            if (string.IsNullOrWhiteSpace(razorpayOrderId) ||
                string.IsNullOrWhiteSpace(razorpayPaymentId) ||
                string.IsNullOrWhiteSpace(razorpaySignature))
                return false;

            string payload = $"{razorpayOrderId}|{razorpayPaymentId}";
            byte[] keyBytes = Encoding.UTF8.GetBytes(_settings.KeySecret);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hash = hmac.ComputeHash(payloadBytes);
            string expected = Convert.ToHexString(hash).ToLowerInvariant();

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(razorpaySignature.Trim().ToLowerInvariant()));
        }
    }
}
