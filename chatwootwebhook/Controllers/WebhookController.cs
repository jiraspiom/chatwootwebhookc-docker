using chatwootwebhook.Models;
using chatwootwebhook.Services;
using Microsoft.AspNetCore.Mvc;

namespace chatwootwebhook.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly IFlowService _flowService;

        public WebhookController(IFlowService flowService)
        {
            _flowService = flowService;
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveWebhook([FromBody] ChatwootEvent chatwootEvent)
        {
            try
            {
                Console.WriteLine($"📩 Webhook recebido: {chatwootEvent.Event}");

                if (chatwootEvent.Event == "message_created" &&
                    chatwootEvent.Message?.MessageType == "incoming")
                {
                    // Processa em background sem aguardar
                    _ = Task.Run(() => _flowService.ProcessMessageAsync(chatwootEvent));
                }

                return Ok("OK");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro no webhook: {ex.Message}");
                return StatusCode(500, "Erro interno");
            }
        }

        [HttpGet("sessions")]
        public IActionResult GetSessions()
        {
            var sessions = _flowService.GetSessions();
            return Ok(new
            {
                ActiveSessions = sessions.Count,
                Sessions = sessions.Select(kvp => new
                {
                    User = kvp.Key,
                    Stage = kvp.Value.Stage,
                    LastInteraction = DateTimeOffset.FromUnixTimeMilliseconds(kvp.Value.LastInteraction).ToString("O"),
                    Data = kvp.Value.Data
                })
            });
        }

        [HttpDelete("sessions")]
        public IActionResult ClearSessions()
        {
            var count = _flowService.GetSessions().Count;
            _flowService.ClearSessions();
            return Ok(new
            {
                Message = $"🧹 {count} sessões removidas",
                Remaining = 0
            });
        }
    }
}
