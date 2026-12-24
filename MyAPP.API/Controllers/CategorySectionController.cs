using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.CategorySection.Dtos;
using MyApp.Application.Features.CategorySection.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorySectionController : ControllerBase
    {
        private readonly ICategorySectionService _service;
        private readonly IFileStorageService _fileService;

        public CategorySectionController(ICategorySectionService service, IFileStorageService fileService)
        {
            _service = service;
            _fileService = fileService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Save-CategorySection")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveCategorySection([FromForm] SaveCategorySectionDto dto, IFormFile? photo, CancellationToken cancellationToken)
        {
            string? path = null;
            if (photo != null && photo.Length > 0)
            {
                var paths = await _fileService.SaveFilesAsync(new[] { photo }, cancellationToken);
                path = paths[0];
            }

            var result = await _service.SaveAsync(dto, path, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("Get-CategorySection")]
        public async Task<IActionResult> GetCategorySection([FromQuery] CategorySectionQueryDto query, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(query, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete-CategorySection")]
        public async Task<IActionResult> DeleteCategorySection(Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return Ok(result);
        }
    }
}
