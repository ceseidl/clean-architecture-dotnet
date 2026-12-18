using Pedidos.Domain;

namespace Pedidos.Application;

public sealed record ItemDto(string Produto, int Quantidade, decimal PrecoUnitario);
public sealed record CriarPedidoCommand(Guid ClienteId, IReadOnlyList<ItemDto> Itens);
public sealed record PedidoCriadoResult(Guid Id, decimal Total);

public sealed class CriarPedidoUseCase(IPedidoRepository repositorio, TimeProvider tempo)
{
    public async Task<PedidoCriadoResult> ExecutarAsync(CriarPedidoCommand comando, CancellationToken ct)
    {
        var pedido = Pedido.Criar(comando.ClienteId, tempo.GetUtcNow());

        foreach (var item in comando.Itens)
            pedido.AdicionarItem(item.Produto, item.Quantidade, item.PrecoUnitario);

        pedido.Confirmar();
        await repositorio.AdicionarAsync(pedido, ct);

        return new PedidoCriadoResult(pedido.Id, pedido.Total);
    }
}
