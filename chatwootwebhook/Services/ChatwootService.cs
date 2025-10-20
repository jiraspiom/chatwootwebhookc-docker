
namespace chatwootwebhook.Services
{
    public class ChatwootService : IChatwootService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly string _apiToken;

        public ChatwootService(IConfiguration configuration)
        {
            _baseUrl = configuration["Chatwoot:BaseUrl"] ?? "https://seu-chatwoot.com";
            _apiToken = configuration["Chatwoot:ApiToken"] ?? "seu_token_aqui";

            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("api_access_token", _apiToken);
        }
        public async Task SendMessageAsync(int accountId, int conversationId, string content)
        {
            try
            {
                var url = $"{_baseUrl}/api/v1/accounts/{accountId}/conversations/{conversationId}/messages";

                var messageData = new
                {
                    content,
                    message_type = "outgoing"
                };

                var response = await _httpClient.PostAsJsonAsync(url, messageData);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"✅ Mensagem enviada para conversa {conversationId}");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ Erro ao enviar mensagem: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao enviar mensagem: {ex.Message}");
            }
        }

        public async Task AddLabelAsync(int accountId, int conversationId, string label)
        {
            try
            {
                var url = $"{_baseUrl}/api/v1/accounts/{accountId}/conversations/{conversationId}/labels";

                var labelData = new
                {
                    labels = new[] { label }
                };

                var response = await _httpClient.PostAsJsonAsync(url, labelData);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"🏷️ Label '{label}' adicionada à conversa {conversationId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro ao adicionar label: {ex.Message}");
            }
        }
    }
}
