using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Coupon.Dtos;
using MyApp.Application.Features.Coupon.Interfaces;
using MyApp.Application.Features.Shopkeeper.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _service;
        private readonly IShopkeeperRepository _shopkeeperRepo;

        public CouponController(ICouponService service, IShopkeeperRepository shopkeeperRepo)
        {
            _service = service;
            _shopkeeperRepo = shopkeeperRepo;
        }

        [Authorize(Roles = "Admin,Shopkeeper")]
        [HttpPost("Save-Coupon")]
        public async Task<IActionResult> SaveCoupon([FromBody] SaveCouponDto dto, CancellationToken cancellationToken)
        {
            var (userId, role) = GetCallerIdentity();
            int? shopkeeperId = null;
            if (role == "Shopkeeper")
            {
                var shop = await _shopkeeperRepo.GetByIdOrUserAsync(null, userId, cancellationToken);
                shopkeeperId = shop?.NumericId;
            }

            var result = await _service.SaveAsync(dto, shopkeeperId, role, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("Get-Coupon")]
        public async Task<IActionResult> GetCoupon([FromQuery] CouponQueryDto query, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(query, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("Validate-Coupon")]
        public async Task<IActionResult> ValidateCoupon([FromQuery] string code, [FromQuery] decimal subtotal, CancellationToken cancellationToken)
        {
            var result = await _service.ValidateAsync(code, subtotal, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Shopkeeper")]
        [HttpDelete("Delete-Coupon")]
        public async Task<IActionResult> DeleteCoupon(Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return Ok(result);
        }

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
