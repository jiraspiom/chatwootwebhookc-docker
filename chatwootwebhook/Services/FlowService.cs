using chatwootwebhook.Models;

namespace chatwootwebhook.Services
{
    public class FlowService : IFlowService
    {
        private readonly IChatwootService _chatwootService;
        private readonly Dictionary<string, UserSession> _userSessions = new();
        private readonly object _lockObject = new();

        public FlowService(IChatwootService chatwootService)
        {
            _chatwootService = chatwootService;
        }

        public async Task ProcessMessageAsync(ChatwootEvent chatwootEvent)
        {
            var userMessage = chatwootEvent.Message?.Content?.ToLower().Trim() ?? "";
            var contactId = chatwootEvent.Message?.Sender?.Id ?? 0;
            var accountId = chatwootEvent.Account?.Id ?? 0;
            var conversationId = chatwootEvent.Conversation?.Id ?? 0;

            var sessionKey = $"{accountId}_{contactId}";

            UserSession userSession;

            lock (_lockObject)
            {
                if (!_userSessions.TryGetValue(sessionKey, out userSession!))
                {
                    userSession = new UserSession { ConversationId = conversationId };
                    _userSessions[sessionKey] = userSession;
                }
            }

            Console.WriteLine($"👤 Processando mensagem de {sessionKey} (stage: {userSession.Stage})");

            var response = ProcessFlow(userSession, userMessage);

            // Atualiza sessão
            userSession.Stage = response.NextStage;
            userSession.LastInteraction = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            foreach (var data in response.SessionData)
            {
                userSession.Data[data.Key] = data.Value;
            }

            lock (_lockObject)
            {
                _userSessions[sessionKey] = userSession;
            }

            // Envia resposta
            if (!string.IsNullOrEmpty(response.Message))
            {
                await _chatwootService.SendMessageAsync(accountId, conversationId, response.Message);
            }

            // Adiciona label se necessário
            if (!string.IsNullOrEmpty(response.Label))
            {
                await _chatwootService.AddLabelAsync(accountId, conversationId, response.Label);
            }

            CleanOldSessions();
        }

        private FlowResponse ProcessFlow(UserSession session, string userMessage)
        {
            return session.Stage switch
            {
                "welcome" => WelcomeStage(session, userMessage),
                "main_menu" => MainMenuStage(session, userMessage),
                "suporte_tecnico" => SuporteTecnicoStage(session, userMessage),
                "vendas" => VendasStage(session, userMessage),
                "reclamacao" => ReclamacaoStage(session, userMessage),
                "suporte_acao" => SuporteAcaoStage(session, userMessage),
                "vendas_acao" => VendasAcaoStage(session, userMessage),
                "finalizar" => FinalizarStage(session, userMessage),
                _ => WelcomeStage(session, userMessage)
            };
        }

        private FlowResponse WelcomeStage(UserSession session, string userMessage)
        {
            var welcomeMessage = @"👋 Olá! Sou seu assistente virtual. 

Como posso ajudar você hoje?

1️⃣ *Suporte Técnico*
2️⃣ *Informações sobre Vendas* 
3️⃣ *Reclamações*
4️⃣ *Falar com humano*

Por favor, digite o número da opção desejada:";

            return new FlowResponse
            {
                Message = welcomeMessage,
                NextStage = "main_menu"
            };
        }

        private FlowResponse MainMenuStage(UserSession session, string userMessage)
        {
            var options = new Dictionary<string, (string next, string label)>
            {
                ["1"] = ("suporte_tecnico", "suporte-tecnico"),
                ["2"] = ("vendas", "vendas"),
                ["3"] = ("reclamacao", "reclamacao"),
                ["4"] = ("finalizar", "atendimento-humano"),
                ["menu"] = ("welcome", "volta-menu")
            };

            if (options.TryGetValue(userMessage, out var selected))
            {
                var stageMessages = new Dictionary<string, string>
                {
                    ["suporte_tecnico"] = "🔧 *Suporte Técnico*\n\nQual problema você está enfrentando?\n\n• Internet lenta\n• Dispositivo não conecta\n• Outro problema",
                    ["vendas"] = "💰 *Vendas*\n\nSobre qual produto você gostaria de informações?\n\n• Plano Básico\n• Plano Premium\n• Promoções",
                    ["reclamacao"] = "📝 *Reclamações*\n\nPor favor, descreva sua reclamação:",
                    ["finalizar"] = "👨‍💼 Transferindo para um de nossos atendentes...\nAguarde um momento por favor!",
                    ["welcome"] = "🔁 Retornando ao menu principal..."
                };

                return new FlowResponse
                {
                    Message = stageMessages[selected.next],
                    NextStage = selected.next,
                    Label = selected.label
                };
            }

            return new FlowResponse
            {
                Message = "❌ Opção inválida. Por favor, digite 1, 2, 3 ou 4:",
                NextStage = "main_menu"
            };
        }

        private FlowResponse SuporteTecnicoStage(UserSession session, string userMessage)
        {
            session.Data["problema"] = userMessage;

            var message = $@"📋 Anotado: ""{userMessage}""

Nossos técnicos já foram informados sobre seu problema.

Gostaria de:
1️⃣ *Abrir um chamado técnico*
2️⃣ *Voltar ao menu anterior*
3️⃣ *Falar com humano*";

            return new FlowResponse
            {
                Message = message,
                NextStage = "suporte_acao",
                SessionData = session.Data
            };
        }

        private FlowResponse SuporteAcaoStage(UserSession session, string userMessage)
        {
            var options = new Dictionary<string, FlowResponse>
            {
                ["1"] = new()
                {
                    Message = $"✅ Chamado técnico aberto! Protocolo: #T{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString().Substring(8)}",
                    NextStage = "finalizar",
                    Label = "chamado-tecnico"
                },
                ["2"] = new()
                {
                    Message = "↩️ Voltando ao menu...",
                    NextStage = "welcome"
                },
                ["3"] = new()
                {
                    Message = "👨‍💼 Transferindo para atendente...",
                    NextStage = "finalizar",
                    Label = "atendimento-humano"
                }
            };

            if (options.TryGetValue(userMessage, out var selected))
            {
                return selected;
            }

            return new FlowResponse
            {
                Message = "❌ Opção inválida. Digite 1, 2 ou 3:",
                NextStage = "suporte_acao"
            };
        }

        private FlowResponse VendasStage(UserSession session, string userMessage)
        {
            session.Data["interesse"] = userMessage;

            var message = $@"💼 Interesse em: ""{userMessage}""

Em breve nosso time de vendas entrará em contato com mais informações!

Deseja:
1️⃣ *Receber mais informações por email*
2️⃣ *Agendar uma demonstração* 
3️⃣ *Voltar ao menu*";

            return new FlowResponse
            {
                Message = message,
                NextStage = "vendas_acao",
                SessionData = session.Data,
                Label = "lead-vendas"
            };
        }

        private FlowResponse VendasAcaoStage(UserSession session, string userMessage)
        {
            var options = new Dictionary<string, FlowResponse>
            {
                ["1"] = new()
                {
                    Message = "📧 Informações enviadas para seu email!",
                    NextStage = "finalizar",
                    Label = "lead-email"
                },
                ["2"] = new()
                {
                    Message = "📅 Demonstração agendada! Entraremos em contato.",
                    NextStage = "finalizar",
                    Label = "demonstracao-agendada"
                },
                ["3"] = new()
                {
                    Message = "↩️ Voltando ao menu...",
                    NextStage = "welcome"
                }
            };

            if (options.TryGetValue(userMessage, out var selected))
            {
                return selected;
            }

            return new FlowResponse
            {
                Message = "❌ Opção inválida. Digite 1, 2 ou 3:",
                NextStage = "vendas_acao"
            };
        }

        private FlowResponse ReclamacaoStage(UserSession session, string userMessage)
        {
            session.Data["reclamacao"] = userMessage;

            var protocolo = Guid.NewGuid().ToString("N")[..9].ToUpper();
            var message = $@"📄 Sua reclamação foi registrada:
""{userMessage}""

Protocolo: #{protocolo}

Nosso time entrará em contato em até 24h.";

            return new FlowResponse
            {
                Message = message,
                NextStage = "finalizar",
                SessionData = session.Data,
                Label = "reclamacao-aberta"
            };
        }

        private FlowResponse FinalizarStage(UserSession session, string userMessage)
        {
            return new FlowResponse
            {
                Message = "Obrigado por entrar em contato! Se precisar de mais alguma coisa, é só digitar 'menu'",
                NextStage = "welcome"
            };
        }

        private void CleanOldSessions()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var thirtyMinutes = 30 * 60 * 1000;
            var cleaned = 0;

            lock (_lockObject)
            {
                var expiredSessions = _userSessions
                    .Where(kvp => now - kvp.Value.LastInteraction > thirtyMinutes)
                    .Select(kvp => kvp.Key)
                    .ToList();

                foreach (var key in expiredSessions)
                {
                    _userSessions.Remove(key);
                    cleaned++;
                }
            }

            if (cleaned > 0)
            {
                Console.WriteLine($"🧹 Limpas {cleaned} sessões expiradas");
            }
        }

        public Dictionary<string, UserSession> GetSessions()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, UserSession>(_userSessions);
            }
        }

        public void ClearSessions()
        {
            lock (_lockObject)
            {
                _userSessions.Clear();
            }
        }
    }
}