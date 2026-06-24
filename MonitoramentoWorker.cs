namespace HardwareTracker.API.Workers;

using HardwareTracker.API.Models;
using HardwareTracker.API.Services;

public class MonitoramentoWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MonitoramentoWorker> _logger;

    public MonitoramentoWorker(IServiceProvider serviceProvider, ILogger<MonitoramentoWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Iniciando checagem de preços: {time}", DateTimeOffset.Now);

            using (var scope = _serviceProvider.CreateScope())
            {
                var scraper = scope.ServiceProvider.GetRequiredService<ScraperService>();
                var notificacao = scope.ServiceProvider.GetRequiredService<NotificacaoService>();

                // MOCK: Lista simulando os produtos cadastrados no seu banco de dados
                var produtosParaMonitorar = new List<Produto>
                {
                    new Produto { Id = 1, Nome = "Placa de Vídeo RTX 4060", Url = "COLOQUE_UMA_URL_REAL_AQUI", PrecoAlvo = 1800.00m }
                };

                foreach (var produto in produtosParaMonitorar)
                {
                    try
                    {
                        decimal precoAtual = await scraper.ObterPrecoAtualAsync(produto.Url);
                        _logger.LogInformation($"Produto: {produto.Nome} | Preço Atual: R$ {precoAtual}");

                        // Se o preço atual for menor ou igual ao alvo que você aceita pagar
                        if (precoAtual <= produto.PrecoAlvo)
                        {
                            await notificacao.EnviarAlertaPrecoBaixouAsync(produto.Nome, precoAtual, produto.Url);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Erro ao verificar produto {produto.Nome}: {ex.Message}");
                    }
                }
            }

            // Aguarda 1 hora antes de rodar o loop novamente
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}