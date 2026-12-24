using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.UserAddress.Dtos;
using MyApp.Application.Features.UserAddress.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserAddressController : ControllerBase
    {
        private readonly IUserAddressService _service;

        public UserAddressController(IUserAddressService service)
        {
            _service = service;
        }

        [HttpPost("Save-Address")]
        public async Task<IActionResult> SaveAddress([FromBody] SaveUserAddressDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.SaveAsync(dto, GetUserId(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("Get-Address")]
        public async Task<IActionResult> GetAddress([FromQuery] Guid? id, CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(id, GetUserId(), cancellationToken);
            return Ok(result);
        }

        [HttpDelete("Delete-Address")]
        public async Task<IActionResult> DeleteAddress(Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, GetUserId(), cancellationToken);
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
