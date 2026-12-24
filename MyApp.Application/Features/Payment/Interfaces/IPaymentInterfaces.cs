using MyApp.Application.Common.Models;
using MyApp.Application.Features.Payment.Dtos;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Payment.Interfaces
{
    public interface IPaymentRepository
    {
        Task<SpActionResultDto> CreatePaymentAsync(PaymentEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> VerifyPaymentAsync(PaymentEntity entity, CancellationToken cancellationToken);
        Task<SpActionResultDto> FailPaymentAsync(PaymentEntity entity, CancellationToken cancellationToken);
        Task<List<PaymentResponseDto>> GetAllAsync(PaymentQueryDto query, CancellationToken cancellationToken);
    }

    public interface IPaymentService
    {
        Task<ApiResponse<object>> CreateRazorpayOrderAsync(CreateRazorpayOrderDto dto, int userId, CancellationToken cancellationToken);
        Task<ApiResponse<object>> VerifyRazorpayPaymentAsync(VerifyRazorpayPaymentDto dto, int userId, CancellationToken cancellationToken);
        Task<ApiResponse<PaginationResponseDto<PaymentResponseDto>>> GetPaymentsAsync(PaymentQueryDto query, int callerUserId, string callerRole, CancellationToken cancellationToken);
    }
}
