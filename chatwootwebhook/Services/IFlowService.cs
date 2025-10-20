using chatwootwebhook.Models;

namespace chatwootwebhook.Services
{
    public interface IFlowService
    {
        Task ProcessMessageAsync(ChatwootEvent chatwootEvent);
        Dictionary<string, UserSession> GetSessions();
        void ClearSessions();
    }
}
