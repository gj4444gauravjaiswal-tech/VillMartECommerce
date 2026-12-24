using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Notification.Dtos;
using MyApp.Application.Features.Notification.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationsController(INotificationService service)
        {
            _service = service;
        }

        [HttpPost("register-device")]
        public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _service.RegisterDeviceAsync(GetUserId(), dto, cancellationToken);
            return Ok(result);
        }

        [HttpGet("Get-Notification")]
        public async Task<IActionResult> GetNotifications([FromQuery] PaginationRequestDto query, CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(GetUserId(), query, cancellationToken);
            return Ok(result);
        }

        [HttpPost("Mark-Read")]
        public async Task<IActionResult> MarkRead([FromQuery] long? id, CancellationToken cancellationToken)
        {
            var result = await _service.MarkReadAsync(GetUserId(), id, cancellationToken);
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
