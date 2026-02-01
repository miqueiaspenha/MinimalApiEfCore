namespace MinimalApiEfCore.Entities;

public class ItemPedido
{
    public int Id { get; set; }
    public string Produto { get; set; } = default!;
    public int Quantidade { get; set; }

    public int PedidoId { get; set; }
    public Pedido Pedido { get; set; } = default!;
}