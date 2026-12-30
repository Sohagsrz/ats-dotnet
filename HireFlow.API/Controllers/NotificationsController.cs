using HireFlow.BLL.Repository.Notification;
using HireFlow.Common.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HireFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetAllByUserId(string userId)
        {
            return Ok(_notificationService.GetAllByUserId(userId));
        }

        [HttpGet("user/{userId}/unread-count")]
        public IActionResult GetUnreadCount(string userId)
        {
            return Ok(_notificationService.GetUnreadCount(userId));
        }

        [HttpPost]
        public IActionResult Create([FromBody] NotificationCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = _notificationService.Create(dto.UserId, dto.Message);
                return CreatedAtAction(nameof(GetAllByUserId), new { userId = dto.UserId }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPut("user/{userId}/{notificationId:int}/read")]
        public IActionResult MarkAsRead(string userId, int notificationId)
        {
            try
            {
                var updated = _notificationService.MarkAsRead(userId, notificationId);
                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPut("user/{userId}/read-all")]
        public IActionResult MarkAllAsRead(string userId)
        {
            try
            {
                _notificationService.MarkAllAsRead(userId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
