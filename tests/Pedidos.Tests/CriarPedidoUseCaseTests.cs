using Pedidos.Application;
using Pedidos.Domain;
using Xunit;

namespace Pedidos.Tests;

public class CriarPedidoUseCaseTests
{
    // Fake simples: o caso de uso roda sem banco, sem HTTP e sem DI.
    private sealed class RepositorioFake : IPedidoRepository
    {
        public List<Pedido> Salvos { get; } = [];

        public Task AdicionarAsync(Pedido pedido, CancellationToken ct)
        {
            Salvos.Add(pedido);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task Cria_e_confirma_pedido_com_total_correto()
    {
        var repositorio = new RepositorioFake();
        var useCase = new CriarPedidoUseCase(repositorio, TimeProvider.System);
        var comando = new CriarPedidoCommand(Guid.NewGuid(),
        [
            new ItemDto("Teclado", 2, 150m),
            new ItemDto("Mouse", 1, 80m)
        ]);

        var resultado = await useCase.ExecutarAsync(comando, CancellationToken.None);

        Assert.Equal(380m, resultado.Total);
        var salvo = Assert.Single(repositorio.Salvos);
        Assert.Equal(StatusPedido.Confirmado, salvo.Status);
    }

    [Fact]
    public async Task Pedido_sem_itens_e_rejeitado_pelo_dominio()
    {
        var useCase = new CriarPedidoUseCase(new RepositorioFake(), TimeProvider.System);
        var comando = new CriarPedidoCommand(Guid.NewGuid(), []);

        await Assert.ThrowsAsync<DomainException>(
            () => useCase.ExecutarAsync(comando, CancellationToken.None));
    }
}
