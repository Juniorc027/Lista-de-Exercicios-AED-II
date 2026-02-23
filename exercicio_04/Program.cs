//Para cada	 produto	 informado	 (nome, preço	 e	 quantidade), escreva	 o	 nome	 do	 produto	
//comprado	 e	 o	 valor	 total	 a	 ser	 pago, considerando	 que	 são	 oferecidos	 descontos	 pelo	
//número	de	unidades	compradas, segundo	a	tabela	abaixo:	
//a.Até  10  unidades: valor total
//b.de   11 a    20	unidades: 10 % de  desconto
//c.de   21  a   50	unidades: 20 % de  desconto
//d.acima de  50	unidades: 25 % de  desconto

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Nome do produto: ");
        string nome = Console.ReadLine();

        Console.Write("Preço unitário (R$): ");
        double preco = double.Parse(Console.ReadLine());

        Console.Write("Quantidade comprada: ");
        int quantidade = int.Parse(Console.ReadLine());

        double total = preco * quantidade;
        double valorFinal;

        if (quantidade <= 10)
        {
            valorFinal = total;
            Console.WriteLine("\nSem desconto (até 10 unidades)");
        }
        else if (quantidade <= 20)
        {
            valorFinal = total * 0.90;
            Console.WriteLine("\nDesconto de 10% aplicado");
        }
        else if (quantidade <= 50)
        {
            valorFinal = total * 0.80;
            Console.WriteLine("\nDesconto de 20% aplicado");
        }
        else
        {
            valorFinal = total * 0.75;
            Console.WriteLine("\nDesconto de 25% aplicado");
        }

        Console.WriteLine($"Produto: {nome}");
        Console.WriteLine($"Quantidade: {quantidade}");
        Console.WriteLine($"Valor total: R$ {valorFinal:F2}");

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}