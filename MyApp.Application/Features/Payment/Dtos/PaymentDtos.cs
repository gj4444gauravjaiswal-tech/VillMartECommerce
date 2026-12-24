using MyApp.Application.Common.Models;

namespace MyApp.Application.Features.Payment.Dtos
{
    public class CreateRazorpayOrderDto
    {
        public int OrderId { get; set; }
    }

    public class VerifyRazorpayPaymentDto
    {
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string RazorpayPaymentId { get; set; } = string.Empty;
        public string RazorpaySignature { get; set; } = string.Empty;
    }

    public class PaymentQueryDto : PaginationRequestDto
    {
        public int? UserId { get; set; }
        public int? OrderId { get; set; }
    }

    public class PaymentResponseDto
    {
        public int NumericId { get; set; }
        public Guid Id { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string PaymentMethod { get; set; } = string.Empty;
        public string? RazorpayOrderId { get; set; }
        public string? RazorpayPaymentId { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string? FailureReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalRecords { get; set; }
    }
}
