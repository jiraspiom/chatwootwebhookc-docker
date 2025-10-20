namespace chatwootwebhook.Services
{
    public interface IChatwootService
    {
        Task SendMessageAsync(int accountId, int conversationId, string content);
        Task AddLabelAsync(int accountId, int conversationId, string label);
    }
}
