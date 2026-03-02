using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationDemo.Api.Data;
using System.Security.Claims;

namespace NotificationDemo.Api.Controllers
{
    [Authorize] 
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUserNotifications()
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var notifications = await context.UserNotifications
                .Include(un => un.Notification)
                .Where(un => un.UserId == userId)
                .OrderByDescending(un => un.Notification.CreatedAt)
                .Select(un => new {
                    un.Notification.Id,
                    un.Notification.Title,
                    un.Notification.Message,
                    un.Notification.EntityType,
                    un.Notification.EntityId,
                    un.Notification.CreatedAt,
                    un.IsRead
                })
                .ToListAsync();

            return Ok(notifications);
        }


        [HttpPut("read/{notificationId}")]
        public async Task<IActionResult> MarkAsRead(Guid notificationId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var un = await context.UserNotifications
                .FirstOrDefaultAsync(u => u.NotificationId == notificationId && u.UserId == userId);

            if (un != null && !un.IsRead)
            {
                un.IsRead = true;
                un.ReadAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            return Ok();
        }
    }
}