using Microsoft.EntityFrameworkCore;
using MinimalApiEfCore.Data;
using MinimalApiEfCore.Dtos;
using MinimalApiEfCore.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/pedidos", async (
    CreatePedidoDto dto,
    AppDbContext context
) =>
{
    var pedido = new Pedido
    {
        ClienteNome = dto.ClienteNome,
        Data = DateTime.UtcNow
    };

    foreach (var itemDto in dto.Itens)
    {
        pedido.Itens.Add(new ItemPedido
        {
            Produto = itemDto.Produto,
            Quantidade = itemDto.Quantidade
        });
    }

    context.Pedidos.Add(pedido);

    await context.SaveChangesAsync();

    return Results.Created($"/pedidos/{pedido.Id}", new { pedido.Id });
})
.WithName("CriarPedido")
.WithOpenApi();

app.MapGet("/", () => "Hello World!");

app.Run();
