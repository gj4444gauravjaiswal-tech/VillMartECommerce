using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Application.Features.Payment.Dtos;
using MyApp.Application.Features.Payment.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Payment.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IOrderRepository _orderRepository;
        private readonly IRazorpayService _razorpayService;

        public PaymentService(
            IPaymentRepository repository,
            IOrderRepository orderRepository,
            IRazorpayService razorpayService)
        {
            _repository = repository;
            _orderRepository = orderRepository;
            _razorpayService = razorpayService;
        }

        public async Task<ApiResponse<object>> CreateRazorpayOrderAsync(CreateRazorpayOrderDto dto, int userId, CancellationToken cancellationToken)
        {
            if (dto.OrderId <= 0)
                throw new AppException("Valid OrderId is required.", 400);

            var order = await _orderRepository.GetByIdAsync(null, dto.OrderId, cancellationToken)
                ?? throw new AppException("Order not found.", 404);

            if (order.UserId != userId)
                throw new AppException("Unauthorized access to order.", 403);

            var rzpOrder = await _razorpayService.CreateOrderAsync(order.TotalAmount, order.OrderNumber, cancellationToken);

            var paymentEntity = new PaymentEntity
            {
                OrderId = order.Id,
                UserId = userId,
                Amount = order.TotalAmount,
                Currency = rzpOrder.Currency,
                PaymentMethod = "Razorpay",
                RazorpayOrderId = rzpOrder.RazorpayOrderId
            };

            await _repository.CreatePaymentAsync(paymentEntity, cancellationToken);

            return ApiResponse<object>.Ok(new
            {
                razorpayOrderId = rzpOrder.RazorpayOrderId,
                amountInPaise = rzpOrder.AmountInPaise,
                currency = rzpOrder.Currency,
                keyId = rzpOrder.KeyId,
                isSimulated = rzpOrder.IsSimulated,
                orderId = order.Id,
                orderNumber = order.OrderNumber
            }, "Razorpay order created.");
        }

        public async Task<ApiResponse<object>> VerifyRazorpayPaymentAsync(VerifyRazorpayPaymentDto dto, int userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(dto.RazorpayOrderId) || string.IsNullOrWhiteSpace(dto.RazorpayPaymentId))
                throw new AppException("Razorpay order ID and payment ID are required.", 400);

            bool valid = _razorpayService.VerifySignature(dto.RazorpayOrderId, dto.RazorpayPaymentId, dto.RazorpaySignature ?? string.Empty);
            if (!valid)
            {
                await _repository.FailPaymentAsync(new PaymentEntity
                {
                    RazorpayOrderId = dto.RazorpayOrderId,
                    FailureReason = "Signature verification failed."
                }, cancellationToken);

                throw new AppException("Payment signature verification failed.", 400);
            }

            var res = await _repository.VerifyPaymentAsync(new PaymentEntity
            {
                UserId = userId,
                RazorpayOrderId = dto.RazorpayOrderId,
                RazorpayPaymentId = dto.RazorpayPaymentId,
                RazorpaySignature = dto.RazorpaySignature
            }, cancellationToken);

            if (!res.Success)
                throw new AppException(res.Message, 400);

            return ApiResponse<object>.Ok(new
            {
                orderId = res.Id,
                razorpayOrderId = dto.RazorpayOrderId,
                razorpayPaymentId = dto.RazorpayPaymentId,
                paymentStatus = "Paid"
            }, res.Message);
        }

        public async Task<ApiResponse<PaginationResponseDto<PaymentResponseDto>>> GetPaymentsAsync(
            PaymentQueryDto query,
            int callerUserId,
            string callerRole,
            CancellationToken cancellationToken)
        {
            if (callerRole != "Admin")
                query.UserId = callerUserId;

            var rows = await _repository.GetAllAsync(query, cancellationToken);
            int total = rows.FirstOrDefault()?.TotalRecords ?? 0;

            return ApiResponse<PaginationResponseDto<PaymentResponseDto>>.Ok(
                PaginationResponseDto<PaymentResponseDto>.Create(rows, total, query.PageNumber, query.PageSize),
                "Payment history fetched successfully.");
        }
    }
}
