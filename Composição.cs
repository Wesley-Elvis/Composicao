public interface IMetodoPagamento
{
    void Pagar(decimal valor);
}

public class PagamentoPix : IMetodoPagamento
{
    public void Pagar(decimal valor)
    {
        Console.WriteLine($"Pagamento de {valor} via PIX realizado.");
    }
}

public class PagamentoCartao : IMetodoPagamento
{
    public void Pagar(decimal valor)
    {
        Console.WriteLine($"Pagamento de {valor} no cartão realizado.");
    }
}

public class Pedido
{
    private readonly IMetodoPagamento _metodoPagamento;

    public Pedido(IMetodoPagamento metodoPagamento)
    {
        _metodoPagamento = metodoPagamento;
    }

    public void Finalizar(decimal valor)
    {
        _metodoPagamento.Pagar(valor);
    }
}

var pagamento = new PagamentoPix();
var pedido = new Pedido(pagamento);

pedido.Finalizar(150);

