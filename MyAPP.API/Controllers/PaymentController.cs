using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Payment.Dtos;
using MyApp.Application.Features.Payment.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        [HttpPost("Create-Razorpay-Order")]
        public async Task<IActionResult> CreateRazorpayOrder([FromBody] CreateRazorpayOrderDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.CreateRazorpayOrderAsync(dto, GetUserId(), cancellationToken);
            return Ok(result);
        }

        [HttpPost("Verify-Razorpay-Payment")]
        public async Task<IActionResult> VerifyRazorpayPayment([FromBody] VerifyRazorpayPaymentDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.VerifyRazorpayPaymentAsync(dto, GetUserId(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("Get-Payment")]
        public async Task<IActionResult> GetPayment([FromQuery] PaymentQueryDto query, CancellationToken cancellationToken)
        {
            var (userId, role) = GetCallerIdentity();
            var result = await _service.GetPaymentsAsync(query, userId, role, cancellationToken);
            return Ok(result);
        }

        private int GetUserId() => GetCallerIdentity().UserId;

        private (int UserId, string Role) GetCallerIdentity()
        {
            string? sub = User.FindFirst("sub")?.Value;
            string role = User.FindFirst("role")?.Value ?? "User";
            if (!int.TryParse(sub, out int userId))
                throw new AppException("Invalid token.", 401);
            return (userId, role);
        }
    }
}
