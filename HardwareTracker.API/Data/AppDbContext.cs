using HardwareTracker.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HardwareTracker.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // 👇 Esses nomes precisam ser IGUAIS aos que você chama no Worker
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<HistoricoPreco> HistoricosPrecos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Força o EF Core a usar o nome exato da tabela no singular que está no seu SSMS
        modelBuilder.Entity<Produto>().ToTable("Produto");
        modelBuilder.Entity<HistoricoPreco>().ToTable("HistoricoPreco");
    }
}