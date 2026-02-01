namespace MinimalApiEfCore.Dtos;

public record CreatePedidoDto(
    string ClienteNome,
    List<CreateItemPedidoDto> Itens
);