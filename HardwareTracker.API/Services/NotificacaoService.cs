using System.Text;
using System.Text.Json;

namespace HardwareTracker.API.Services;

public class NotificacaoService
{
    private readonly HttpClient _httpClient;
    // Substitua pelo link gerado no seu canal do Discord
    private const string DiscordWebhookUrl = "https://discord.com/api/webhooks/1519167004727316562/6-8uEdGrILXUb_Df4OfmA4rlqE5epiZvyJU44oqPvTPuBHyihmJiXSQlHUPnfKmztgJU";

    public NotificacaoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task EnviarAlertaPrecoBaixouAsync(string nomeProduto, decimal precoAtual, string url)
    {
        var mensagem = new
        {
            content = $"🚨 **O PREÇO BAIXOU!** 🚨\n**Produto:** {nomeProduto}\n**Preço Atual:** R$ {precoAtual:N2}\n👉 [Ir para o site]({url})"
        };

        var json = JsonSerializer.Serialize(mensagem);
        var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

        await _httpClient.PostAsync(DiscordWebhookUrl, conteudo);
    }
}