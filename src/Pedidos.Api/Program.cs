using Pedidos.Application;
using Pedidos.Domain;
using Pedidos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure();
builder.Services.AddScoped<CriarPedidoUseCase>();

var app = builder.Build();

app.MapPost("/pedidos", async (CriarPedidoCommand comando, CriarPedidoUseCase useCase, CancellationToken ct) =>
{
    try
    {
        var resultado = await useCase.ExecutarAsync(comando, ct);
        return Results.Created($"/pedidos/{resultado.Id}", resultado);
    }
    catch (DomainException ex)
    {
        return Results.UnprocessableEntity(new { erro = ex.Message });
    }
});

app.Run();
