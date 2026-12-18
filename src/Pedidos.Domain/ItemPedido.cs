namespace Pedidos.Domain;

public sealed record ItemPedido(string Produto, int Quantidade, decimal PrecoUnitario)
{
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
