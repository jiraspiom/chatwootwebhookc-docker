namespace chatwootwebhook.Models
{
    public class UserSession
    {
        public string Stage { get; set; } = "welcome";
        public Dictionary<string, object> Data { get; set; } = new();
        public long LastInteraction { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        public int? ConversationId { get; set; }
    }
}
