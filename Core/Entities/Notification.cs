namespace NotificationDemo.Api.Core.Entities
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        // Frontend uses these for dynamic routing (e.g., entityType: "product", entityId: "123")
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();
    }

    public class UserNotification
    {
        public Guid NotificationId { get; set; }
        public Notification Notification { get; set; } = null!;

        public string UserId { get; set; } = string.Empty; 

        // Frontend uses this to render UI (Unread counter, bold text)
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
