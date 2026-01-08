using PayOsDemo.Contract;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace PayOsDemo.Implementation
{
    public class PayOsService : IPayOsService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public PayOsService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<string> CreatePaymentLinkAsync(
            int amountVnd,
            string orderCode,
            string description)
        {
            if (!long.TryParse(orderCode, out var orderCodeNum))
                throw new Exception("OrderCode phải là số để gửi PayOS");

            if (description.Length > 25)
                description = description[..25];

            // 👉 đọc trực tiếp từ appsettings
            var clientId = _config["PayOS:ClientId"];
            var apiKey = _config["PayOS:ApiKey"];
            var checksum = _config["PayOS:ChecksumKey"];
            var returnUrl = _config["PayOS:ReturnUrl"];
            var cancelUrl = _config["PayOS:CancelUrl"];

            if (clientId == null || apiKey == null || checksum == null)
                throw new Exception("Thiếu cấu hình PayOS trong appsettings");

            var raw =
                $"amount={amountVnd}" +
                $"&cancelUrl={cancelUrl}" +
                $"&description={description}" +
                $"&orderCode={orderCodeNum}" +
                $"&returnUrl={returnUrl}";

            var signature = HmacSha256(raw, checksum);

            var payload = new
            {
                orderCode = orderCodeNum,
                amount = amountVnd,
                description,
                cancelUrl,
                returnUrl,
                signature
            };

            var req = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api-merchant.payos.vn/v2/payment-requests");

            req.Headers.Add("x-client-id", clientId);
            req.Headers.Add("x-api-key", apiKey);
            req.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var res = await _http.SendAsync(req);
            var body = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
                throw new Exception($"PayOS error: {body}");

            using var doc = JsonDocument.Parse(body);
            return doc.RootElement
                .GetProperty("data")
                .GetProperty("checkoutUrl")
                .GetString()!;
        }

        public bool VerifyWebhookSignature(
            Dictionary<string, object?> data,
            string signature)
        {
            var checksum = _config["PayOS:ChecksumKey"]
                ?? throw new Exception("Thiếu ChecksumKey");

            var flat = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (k, v) in data)
                flat[k] = v?.ToString() ?? "";

            var raw = string.Join("&",
                flat.OrderBy(x => x.Key)
                    .Select(x => $"{x.Key}={x.Value}"));

            var expected = HmacSha256(raw, checksum);
            return expected.Equals(signature, StringComparison.OrdinalIgnoreCase);
        }

        private static string HmacSha256(string input, string key)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
            return BitConverter.ToString(hash)
                .Replace("-", "")
                .ToLowerInvariant();
        }
    }
}
