namespace HardwareTracker.API.Models;

public class HistoricoPreco
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public decimal Preco { get; set; }
    public DateTime DataVerificacao { get; set; } = DateTime.Now;

    // Propriedade de navegação para o C# saber a quem esse histórico pertence 
    public Produto? Produto { get; set; }
}