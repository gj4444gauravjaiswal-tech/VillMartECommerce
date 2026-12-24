using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Product.Dtos;
using MyApp.Application.Features.Product.Interfaces;
using MyApp.Application.Features.Shopkeeper.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly IShopkeeperRepository _shopkeeperRepo;
        private readonly IFileStorageService _fileService;

        public ProductController(
            IProductService service,
            IShopkeeperRepository shopkeeperRepo,
            IFileStorageService fileService)
        {
            _service = service;
            _shopkeeperRepo = shopkeeperRepo;
            _fileService = fileService;
        }

        [Authorize(Roles = "Admin,Shopkeeper")]
        [HttpPost("Save-Product")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveProduct([FromForm] SaveProductDto dto, IFormFile? photo, CancellationToken cancellationToken)
        {
            string? path = null;
            if (photo != null && photo.Length > 0)
            {
                var paths = await _fileService.SaveFilesAsync(new[] { photo }, cancellationToken);
                path = paths[0];
            }

            var (userId, role) = GetCallerIdentity();
            int? shopkeeperId = null;
            if (role == "Shopkeeper")
            {
                var shop = await _shopkeeperRepo.GetByIdOrUserAsync(null, userId, cancellationToken);
                shopkeeperId = shop?.NumericId;
            }

            var result = await _service.SaveAsync(dto, path, shopkeeperId, role, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("Get-Product")]
        public async Task<IActionResult> GetProduct([FromQuery] ProductQueryDto query, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Shopkeeper")]
        [HttpDelete("Delete-Product")]
        public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
        {
            var (userId, role) = GetCallerIdentity();
            int? shopkeeperId = null;
            if (role == "Shopkeeper")
            {
                var shop = await _shopkeeperRepo.GetByIdOrUserAsync(null, userId, cancellationToken);
                shopkeeperId = shop?.NumericId;
            }

            var result = await _service.DeleteAsync(id, shopkeeperId, role, cancellationToken);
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
