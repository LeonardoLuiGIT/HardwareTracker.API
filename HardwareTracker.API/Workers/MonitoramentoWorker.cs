namespace HardwareTracker.API.Workers;

using HardwareTracker.API.Data;
using HardwareTracker.API.Models;
using HardwareTracker.API.Services;
using Microsoft.EntityFrameworkCore;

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
            _logger.LogInformation("Iniciando checagem de preços no banco de dados: {time}", DateTimeOffset.Now);

            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var scraper = scope.ServiceProvider.GetRequiredService<ScraperService>();
                var notificacao = scope.ServiceProvider.GetRequiredService<NotificacaoService>();

                // 1. Busca todos os produtos ativos direto do SQL Server
                var produtosParaMonitorar = await context.Produtos.Where(p => p.Ativo).ToListAsync();

                foreach (var produto in produtosParaMonitorar)
                {
                    try
                    {
                        decimal precoAtual = await scraper.ObterPrecoAtualAsync(produto.Url);
                        _logger.LogInformation($"Produto: {produto.Nome} | Preço Atual: R$ {precoAtual}");

                        // 2. Cria e salva o registro no Histórico
                        var historico = new HistoricoPreco
                        {
                            ProdutoId = produto.Id,
                            Preco = precoAtual,
                            DataVerificacao = DateTime.Now
                        };

                        context.HistoricosPrecos.Add(historico);
                        await context.SaveChangesAsync();

                        // 3. Se o preço for menor ou igual ao alvo, dispara o Discord
                        if (precoAtual <= produto.PrecoAlvo)
                        {
                            await notificacao.EnviarAlertaPrecoBaixouAsync(produto.Nome, precoAtual, produto.Url);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Erro ao processar produto {produto.Nome}: {ex.Message}");
                    }
                }
            }

            // Aguarda 1 hora antes de verificar novamente
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}