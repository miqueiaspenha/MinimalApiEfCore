namespace MinimalApiEfCore.Entities;

public class Pedido
{
    public int Id { get; set; }
    public string ClienteNome { get; set; } = default!;
    public DateTime Data { get; set; }

    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
}

