using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using MyApp.Application.Common.Models;
using MyApp.Infrastructure.ExternalServices.Payments;
using Xunit;

namespace MyApp.Tests;

public class RazorpayServiceTests
{
    [Fact]
    public void VerifySignature_ReturnsTrueForValidHmacSha256()
    {
        const string secret = "live_test_secret_987654321";
        var service = new RazorpayService(
            Options.Create(new RazorpaySettings
            {
                KeyId = "rzp_test_123456789",
                KeySecret = secret,
                Currency = "INR"
            }),
            Mock.Of<ILogger<RazorpayService>>());

        const string orderId = "order_RzpTest001";
        const string paymentId = "pay_RzpTest001";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        string signature = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{orderId}|{paymentId}"))).ToLowerInvariant();

        Assert.True(service.VerifySignature(orderId, paymentId, signature));
        Assert.False(service.VerifySignature(orderId, paymentId, "invalid_signature"));
    }
}
