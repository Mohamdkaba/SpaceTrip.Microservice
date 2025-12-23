using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpaceTrip.Microservices.DTOs;
using SpaceTrip.Microservices.Services;
using System.Security.Claims;

namespace SpaceTrip.Microservices.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationsController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        private string? CurrentUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpPost("confirmation")]
        public IActionResult SendConfirmation(NotificationRequestDto dto)
        {
            var userId = CurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Token invalide.");

            if (string.IsNullOrEmpty(dto.Type) || string.IsNullOrEmpty(dto.Message))
                return BadRequest("Données de notification invalides.");

            var result = _notificationService.SendConfirmation(dto.Type, dto.Message);

            return Ok(new
            {
                userId,
                message = result
            });
        }
    }
}
