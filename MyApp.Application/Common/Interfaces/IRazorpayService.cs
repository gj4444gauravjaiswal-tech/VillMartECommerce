namespace MyApp.Application.Common.Interfaces
{
    public record RazorpayOrderCreateResult(string RazorpayOrderId, long AmountInPaise, string Currency, string KeyId, bool IsSimulated);

    public interface IRazorpayService
    {
        Task<RazorpayOrderCreateResult> CreateOrderAsync(decimal amountInRupees, string receiptNumber, CancellationToken cancellationToken = default);
        bool VerifySignature(string razorpayOrderId, string razorpayPaymentId, string razorpaySignature);
    }
}
