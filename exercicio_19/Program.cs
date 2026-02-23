//. Identifique as classes     e implemente	 um	 programa	 para	 a	 seguinte	 especificação:	 “O
//supermercado	 vende	 diferentes	 tipos	 de	 produtos.	 Cada	 produto	 tem	 um	 preço	 e	 uma	
//quantidade	em	estoque.	Um	pedido	de	um	cliente	é	composto	de	itens, onde	cada	item	
//especifica	o	produto	que	o	cliente	deseja	e	a	respectiva	quantidade. Esse	pedido	pode	ser	
//pago	em	dinheiro, cheque	ou	cartão.”

using System;

class Produto
{
    private string nome;
    private double preco;
    private int estoque;

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public double Preco
    {
        get { return preco; }
        set { if (value >= 0) preco = value; }
    }

    public int Estoque
    {
        get { return estoque; }
        set { if (value >= 0) estoque = value; }
    }
}

class ItemPedido
{
    private Produto produto;
    private int quantidade;

    public Produto Produto
    {
        get { return produto; }
        set { produto = value; }
    }

    public int Quantidade
    {
        get { return quantidade; }
        set { if (value > 0) quantidade = value; }
    }

    public double ValorTotal()
    {
        return Quantidade * Produto.Preco;
    }
}

class Pedido
{
    private ItemPedido item;
    private string formaPagamento;

    public ItemPedido Item
    {
        get { return item; }
        set { item = value; }
    }

    public string FormaPagamento
    {
        get { return formaPagamento; }
        set { formaPagamento = value; }
    }

    public double Total()
    {
        if (item == null) return 0;
        return item.ValorTotal();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Produto prod = new Produto();

        Console.Write("Nome do produto: ");
        prod.Nome = Console.ReadLine();

        Console.Write("Preço unitário: R$ ");
        prod.Preco = double.Parse(Console.ReadLine());

        Console.Write("Quantidade em estoque: ");
        prod.Estoque = int.Parse(Console.ReadLine());

        ItemPedido item = new ItemPedido();
        item.Produto = prod;

        Console.Write("Quantidade desejada: ");
        item.Quantidade = int.Parse(Console.ReadLine());

        if (item.Quantidade > prod.Estoque)
        {
            Console.WriteLine("\nEstoque insuficiente! Qtd disponivel: " + prod.Estoque);
            return;
        }
        prod.Estoque -= item.Quantidade;

        Pedido pedido = new Pedido();
        pedido.Item = item;

        Console.Write("Forma de pagamento (dinheiro / cheque / cartao): ");
        pedido.FormaPagamento = Console.ReadLine().ToLower();

        Console.WriteLine("\n--- Resumo do Pedido ---");
        Console.WriteLine($"{item.Quantidade} x {prod.Nome}");
        Console.WriteLine($"Valor total: R$ {pedido.Total():F2}");
        Console.WriteLine($"Pagamento: {pedido.FormaPagamento}");
        Console.WriteLine($"Estoque restante: {prod.Estoque}");
    }
}