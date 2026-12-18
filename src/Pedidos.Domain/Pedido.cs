namespace Pedidos.Domain;

public enum StatusPedido { Rascunho, Confirmado }

public sealed class Pedido
{
    private readonly List<ItemPedido> _itens = [];

    private Pedido(Guid id, Guid clienteId, DateTimeOffset criadoEm)
    {
        Id = id;
        ClienteId = clienteId;
        CriadoEm = criadoEm;
        Status = StatusPedido.Rascunho;
    }

    public Guid Id { get; }
    public Guid ClienteId { get; }
    public DateTimeOffset CriadoEm { get; }
    public StatusPedido Status { get; private set; }
    public IReadOnlyList<ItemPedido> Itens => _itens;
    public decimal Total => _itens.Sum(i => i.Subtotal);

    public static Pedido Criar(Guid clienteId, DateTimeOffset agora)
    {
        if (clienteId == Guid.Empty)
            throw new DomainException("O pedido precisa de um cliente.");

        return new Pedido(Guid.NewGuid(), clienteId, agora);
    }

    public void AdicionarItem(string produto, int quantidade, decimal precoUnitario)
    {
        if (Status != StatusPedido.Rascunho)
            throw new DomainException("Pedido confirmado não aceita novos itens.");
        if (string.IsNullOrWhiteSpace(produto))
            throw new DomainException("O item precisa de um produto.");
        if (quantidade <= 0)
            throw new DomainException("A quantidade deve ser maior que zero.");
        if (precoUnitario <= 0)
            throw new DomainException("O preço unitário deve ser maior que zero.");

        _itens.Add(new ItemPedido(produto, quantidade, precoUnitario));
    }

    public void Confirmar()
    {
        if (_itens.Count == 0)
            throw new DomainException("Pedido sem itens não pode ser confirmado.");

        Status = StatusPedido.Confirmado;
    }
}
