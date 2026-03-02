using Microsoft.AspNetCore.SignalR;
using NotificationDemo.Api.Core.Entities;
using NotificationDemo.Api.Data;
using NotificationDemo.Api.Hubs;

namespace NotificationDemo.Api.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(AppDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task SendNotificationAsync(string title, string message, string entityType, string entityId, List<string> userIds)
        {
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                Title = title,
                Message = message,
                EntityType = entityType,
                EntityId = entityId
            };

            foreach (var userId in userIds)
            {
                notification.UserNotifications.Add(new UserNotification { UserId = userId, IsRead = false });
            }

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();


            await _hubContext.Clients.Users(userIds).SendAsync("ReceiveNotification", new
            {
                notification.Id,
                notification.Title,
                notification.Message,
                notification.EntityType,
                notification.EntityId,
                notification.CreatedAt,
                IsRead = false
            });
        }
    }
}
