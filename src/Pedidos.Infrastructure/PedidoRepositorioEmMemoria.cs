using System.Collections.Concurrent;
using Pedidos.Application;
using Pedidos.Domain;

namespace Pedidos.Infrastructure;

// Implementação trocável: em produção seria EF Core, Dapper etc.
public sealed class PedidoRepositorioEmMemoria : IPedidoRepository
{
    private readonly ConcurrentDictionary<Guid, Pedido> _pedidos = new();

    public Task AdicionarAsync(Pedido pedido, CancellationToken ct)
    {
        _pedidos[pedido.Id] = pedido;
        return Task.CompletedTask;
    }
}
