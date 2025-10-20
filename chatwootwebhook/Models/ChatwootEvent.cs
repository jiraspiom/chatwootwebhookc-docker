namespace chatwootwebhook.Models
{
    public class ChatwootEvent
    {
        public string Event { get; set; } = string.Empty;
        public int Id { get; set; }
        public Conversation? Conversation { get; set; }
        public Message? Message { get; set; }
        public Account? Account { get; set; }
    }

    public class Conversation
    {
        public int Id { get; set; }
        public int InboxId { get; set; }
        public ContactInbox? ContactInbox { get; set; }
    }

    public class ContactInbox
    {
        public int InboxId { get; set; }
    }

    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text";
        public Dictionary<string, object> ContentAttributes { get; set; } = new();
        public long CreatedAt { get; set; }
        public bool Private { get; set; }
        public string? SourceId { get; set; }
        public Sender? Sender { get; set; }
    }

    public class Sender
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class Account
    {
        public int Id { get; set; }
    }
}
