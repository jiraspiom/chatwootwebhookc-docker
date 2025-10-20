using chatwootwebhook.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// Configurações
builder.Services.Configure<ChatwootSettings>(builder.Configuration.GetSection("Chatwoot"));

builder.Services.AddOpenApi();

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IChatwootService, ChatwootService>();
builder.Services.AddSingleton<IFlowService, FlowService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapGet("/", () =>
{
    var memory = GC.GetTotalMemory(forceFullCollection: false);
    return new
    {
        Status = "Bot Online",
        Runtime = ".NET 9.0",
        Memory = $"{Math.Round(memory / 1024.0 / 1024.0, 2)}MB",
        Uptime = $"{Math.Round((DateTime.Now - DateTime.UtcNow.AddSeconds(-Environment.TickCount / 1000.0)).TotalSeconds)}s"
    };
});

app.Run();

// Configurações do Chatwoot
public class ChatwootSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiToken { get; set; } = string.Empty;
}
