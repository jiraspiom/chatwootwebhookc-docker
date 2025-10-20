namespace chatwootwebhook.Models
{
    public class FlowResponse
    {
        public string? Message { get; set; }
        public string NextStage { get; set; } = "welcome";
        public Dictionary<string, object> SessionData { get; set; } = new();
        public string? Label { get; set; }
    }
}
