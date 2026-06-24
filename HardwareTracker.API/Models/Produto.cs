namespace HardwareTracker.API.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public decimal PrecoAlvo { get; set; }
    public bool Ativo { get; set; } = true;

    // Um produto pode ter vários registros de histórico
    public List<HistoricoPreco> Historicos { get; set; } = new();
}