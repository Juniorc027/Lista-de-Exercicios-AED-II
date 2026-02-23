//Faça uma	 programa	 para	 representar	a	árvore	genealógica	 de	 uma	 família.	 Para	 tal, crie	
//uma	classe	Pessoa	que	permita	indicar, além	de	nome	e	idade, o	pai	e	a	mãe.	Tenha	em	
//mente	que	pai	e	mãe	também	são	do	tipo	Pessoa


using System;

class Pessoa
{
    private string nome;
    private int idade;
    private Pessoa pai;
    private Pessoa mae;

    public string Nome { get => nome; set => nome = value; }
    public int Idade { get => idade; set => idade = value; }
    public Pessoa Pai { get => pai; set => pai = value; }
    public Pessoa Mae { get => mae; set => mae = value; }

    public void Mostrar(int nivel = 0)
    {
        string espaco = new string(' ', nivel * 4);
        Console.WriteLine($"{espaco}{Nome} ({Idade} anos)");

        if (Pai != null)
        {
            Console.WriteLine($"{espaco} Pai:");
            Pai.Mostrar(nivel + 1);
        }

        if (Mae != null)
        {
            Console.WriteLine($"{espaco} Mãe:");
            Mae.Mostrar(nivel + 1);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Cadastro da pessoa principal ===");
        Pessoa principal = new Pessoa();
        Console.Write("Nome: "); principal.Nome = Console.ReadLine();
        Console.Write("Idade: "); principal.Idade = int.Parse(Console.ReadLine());

        Console.Write("\n=== Pai (enter para pular) ===\nNome do pai: ");
        string nomePai = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nomePai))
        {
            principal.Pai = new Pessoa();
            principal.Pai.Nome = nomePai;
            Console.Write("Idade do pai: ");
            principal.Pai.Idade = int.Parse(Console.ReadLine());
        }

        Console.Write("\n=== Mãe (enter para pular) ===\nNome da mãe: ");
        string nomeMae = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nomeMae))
        {
            principal.Mae = new Pessoa();
            principal.Mae.Nome = nomeMae;
            Console.Write("Idade da mãe: ");
            principal.Mae.Idade = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nÁrvore genealógica:");
        principal.Mostrar();
    }
}