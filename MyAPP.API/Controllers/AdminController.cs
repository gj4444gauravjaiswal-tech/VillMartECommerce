using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.AdminManagement.Dtos;
using MyApp.Application.Features.AdminManagement.Interfaces;
using MyApp.Application.Features.Category.Dtos;
using MyApp.Application.Features.Category.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IFileStorageService _fileService;
        private readonly ICategoryService _categoryService;
        private readonly IAdminService _adminService;

        public AdminController(
            IFileStorageService fileService,
            ICategoryService categoryService,
            IAdminService adminService)
        {
            _fileService = fileService;
            _categoryService = categoryService;
            _adminService = adminService;
        }

        [Authorize]
        [HttpPost("upload-single")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadSingle(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                throw new AppException("A valid file is required.", 400);

            IReadOnlyList<string> urls = await _fileService.SaveFilesAsync(new[] { file }, cancellationToken);
            return Ok(new { fileUrl = urls[0] });
        }

        [Authorize]
        [HttpPost("upload-multiple")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMultiple(List<IFormFile> files, CancellationToken cancellationToken)
        {
            if (files == null || files.Count == 0)
                throw new AppException("At least one file is required.", 400);

            IReadOnlyList<string> urls = await _fileService.SaveFilesAsync(files, cancellationToken);
            return Ok(new { fileUrls = urls });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Save-Category")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveCategory([FromForm] SaveCategoryDto dto, IFormFile? photo, CancellationToken cancellationToken)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.CategoryName))
                throw new AppException("CategoryName is required.", 400);

            string? path = null;
            if (photo != null && photo.Length > 0)
            {
                var paths = await _fileService.SaveFilesAsync(new[] { photo }, cancellationToken);
                path = paths[0];
            }

            var res = await _categoryService.SaveCategory(dto, path, cancellationToken);
            return StatusCode(res.StatusCode, res);
        }

        [AllowAnonymous]
        [HttpGet("Get-Category")]
        public async Task<IActionResult> GetCategory(Guid? Id, CancellationToken cancellationToken)
        {
            var result = await _categoryService.GetCategory(Id, cancellationToken);
            return Ok(ApiResponse<List<CategoryResponseDto>>.Ok(result, "Data Fetched Successfully"));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete-Category")]
        public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken)
        {
            var result = await _categoryService.DeleteCategory(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Get-Dashboard")]
        public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
        {
            var result = await _adminService.GetDashboardAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Get-Users")]
        public async Task<IActionResult> GetUsers([FromQuery] AdminUserQueryDto query, CancellationToken cancellationToken)
        {
            var result = await _adminService.GetUsersAsync(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Save-User")]
        public async Task<IActionResult> SaveUser([FromBody] UpdateAdminUserDto dto, CancellationToken cancellationToken)
        {
            var result = await _adminService.UpdateUserAsync(dto, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Shopkeeper")]
        [HttpGet("Get-DeliveryPartners")]
        public async Task<IActionResult> GetDeliveryPartners(CancellationToken cancellationToken)
        {
            var result = await _adminService.GetDeliveryPartnersAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Get-Commission-Ledger")]
        public async Task<IActionResult> GetCommissionLedger([FromQuery] PaginationRequestDto query, CancellationToken cancellationToken)
        {
            var result = await _adminService.GetCommissionLedgerAsync(query, cancellationToken);
            return Ok(result);
        }
    }
}
