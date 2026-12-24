using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Shopkeeper.Dtos;
using MyApp.Application.Features.Shopkeeper.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopkeeperController : ControllerBase
    {
        private readonly IShopkeeperService _service;
        private readonly IShopkeeperRepository _repository;
        private readonly IFileStorageService _fileService;

        public ShopkeeperController(
            IShopkeeperService service,
            IShopkeeperRepository repository,
            IFileStorageService fileService)
        {
            _service = service;
            _repository = repository;
            _fileService = fileService;
        }

        [Authorize]
        [HttpPost("Save-Shopkeeper")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveShopkeeper(
            [FromForm] SaveShopkeeperDto dto,
            IFormFile? logo,
            IFormFile? banner,
            CancellationToken cancellationToken)
        {
            string? logoUrl = null;
            string? bannerUrl = null;

            if (logo != null && logo.Length > 0)
            {
                var paths = await _fileService.SaveFilesAsync(new[] { logo }, cancellationToken);
                logoUrl = paths[0];
            }

            if (banner != null && banner.Length > 0)
            {
                var paths = await _fileService.SaveFilesAsync(new[] { banner }, cancellationToken);
                bannerUrl = paths[0];
            }

            var result = await _service.SaveAsync(dto, GetUserId(), logoUrl, bannerUrl, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("Get-Shopkeeper")]
        public async Task<IActionResult> GetShopkeeper([FromQuery] ShopkeeperQueryDto query, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(query, cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("My-Shop")]
        public async Task<IActionResult> GetMyShop(CancellationToken cancellationToken)
        {
            var result = await _service.GetMyShopAsync(GetUserId(), cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Shopkeeper,Admin")]
        [HttpGet("Dashboard")]
        public async Task<IActionResult> GetDashboard([FromQuery] int? shopkeeperId, CancellationToken cancellationToken)
        {
            int targetId = shopkeeperId ?? (await _repository.GetByIdOrUserAsync(null, GetUserId(), cancellationToken))?.NumericId ?? 0;
            var result = await _service.GetDashboardAsync(targetId, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Shopkeeper,Admin")]
        [HttpGet("Customers")]
        public async Task<IActionResult> GetCustomers([FromQuery] PaginationRequestDto query, [FromQuery] int? shopkeeperId, CancellationToken cancellationToken)
        {
            int targetId = shopkeeperId ?? (await _repository.GetByIdOrUserAsync(null, GetUserId(), cancellationToken))?.NumericId ?? 0;
            var result = await _service.GetCustomersAsync(targetId, query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Approve-Shopkeeper")]
        public async Task<IActionResult> ApproveShopkeeper([FromBody] ShopkeeperApprovalDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.UpdateApprovalAsync(dto, GetUserId(), cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete-Shopkeeper")]
        public async Task<IActionResult> DeleteShopkeeper(Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return Ok(result);
        }

        private int GetUserId()
        {
            string? sub = User.FindFirst("sub")?.Value;
            if (!int.TryParse(sub, out int userId))
                throw new AppException("Invalid token.", 401);
            return userId;
        }
    }
}
