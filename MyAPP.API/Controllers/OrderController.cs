using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Order.Dtos;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Application.Features.Shopkeeper.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        private readonly IShopkeeperRepository _shopkeeperRepo;

        public OrderController(IOrderService service, IShopkeeperRepository shopkeeperRepo)
        {
            _service = service;
            _shopkeeperRepo = shopkeeperRepo;
        }

        [HttpPost("Save-Order")]
        public async Task<IActionResult> SaveOrder([FromBody] SaveOrderDto dto, CancellationToken cancellationToken)
        {
            var (userId, role) = GetCallerIdentity();
            var result = await _service.SaveAsync(dto, userId, role, cancellationToken);
            return Ok(result);
        }

        [HttpGet("Get-Order")]
        public async Task<IActionResult> GetOrder([FromQuery] OrderQueryDto query, CancellationToken cancellationToken)
        {
            var (userId, role) = GetCallerIdentity();
            int? shopkeeperId = null;
            if (role == "Shopkeeper")
            {
                var shop = await _shopkeeperRepo.GetByIdOrUserAsync(null, userId, cancellationToken);
                shopkeeperId = shop?.NumericId;
            }

            var result = await _service.GetAsync(query, userId, role, shopkeeperId, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("Delete-Order")]
        public async Task<IActionResult> DeleteOrder(Guid id, CancellationToken cancellationToken)
        {
            var (userId, role) = GetCallerIdentity();
            var result = await _service.CancelAsync(id, userId, role, cancellationToken);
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
