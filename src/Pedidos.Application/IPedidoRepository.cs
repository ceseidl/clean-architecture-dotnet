using Pedidos.Domain;

namespace Pedidos.Application;

// O contrato vive no núcleo; quem implementa é a Infrastructure.
public interface IPedidoRepository
{
    Task AdicionarAsync(Pedido pedido, CancellationToken ct);
}
