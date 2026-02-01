namespace MinimalApiEfCore.Data;

using Microsoft.EntityFrameworkCore;
using MinimalApiEfCore.Entities;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }


    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedidos => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItemPedido>()
        .HasOne(i => i.Pedido)
        .WithMany(p => p.Itens)
        .HasForeignKey(i => i.PedidoId);
    }
}