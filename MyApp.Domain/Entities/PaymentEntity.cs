namespace MyApp.Domain.Entities
{
    public class PaymentEntity
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string PaymentMethod { get; set; } = "Razorpay";
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string? RazorpayPaymentId { get; set; }
        public string? RazorpaySignature { get; set; }
        public string? FailureReason { get; set; }
        public string? PayloadJson { get; set; }
    }
}
