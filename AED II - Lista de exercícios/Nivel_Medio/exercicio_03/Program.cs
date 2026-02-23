using System;

class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    public Pessoa()
    {
        Nome = "Sem nome";
        Idade = 0;
    }

    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Nome: {Nome} | Idade: {Idade} anos");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Pessoa[] pessoas = new Pessoa[3];

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nPessoa {i + 1}:");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int idade = int.Parse(Console.ReadLine());

            pessoas[i] = new Pessoa(nome, idade);
        }


        int indiceMaisVelha = 0;
        for (int i = 1; i < 3; i++)
        {
            if (pessoas[i].Idade > pessoas[indiceMaisVelha].Idade)
            {
                indiceMaisVelha = i;
            }
        }

        Console.WriteLine("\n=== Resultado ===");
        Console.WriteLine("Pessoa mais velha:");
        pessoas[indiceMaisVelha].ExibirDados();

        Console.WriteLine("\nTodas as pessoas cadastradas:");
        for (int i = 0; i < 3; i++)
        {
            pessoas[i].ExibirDados();
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}