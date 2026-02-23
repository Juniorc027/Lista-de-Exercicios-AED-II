//Faça um	 programa	 para	 controle	 de	 empréstimo	 de	 livros, com	 as	 classes Emprestimo,
//Livro e	Pessoa.

using System;

class Livro
{
    private string titulo;
    private string autor;
    private bool disponivel = true;

    public string Titulo { get => titulo; set => titulo = value; }
    public string Autor { get => autor; set => autor = value; }
    public bool Disponivel { get => disponivel; set => disponivel = value; }
}

class Pessoa
{
    private string nome;

    public string Nome { get => nome; set => nome = value; }
}

class Emprestimo
{
    private Livro livro;
    private Pessoa pessoa;
    private DateTime dataEmprestimo;

    public Livro Livro { get => livro; set => livro = value; }
    public Pessoa Pessoa { get => pessoa; set => pessoa = value; }
    public DateTime DataEmprestimo { get => dataEmprestimo; set => dataEmprestimo = value; }

    public void Registrar()
    {
        if (!livro.Disponivel)
        {
            Console.WriteLine("Livro não disponível para empréstimo.");
            return;
        }

        DataEmprestimo = DateTime.Now;
        livro.Disponivel = false;
        Console.WriteLine("Empréstimo registrado com sucesso!");
    }

    public void Devolver()
    {
        if (livro.Disponivel)
        {
            Console.WriteLine("Este livro já está disponível.");
            return;
        }

        livro.Disponivel = true;
        Console.WriteLine("Livro devolvido com sucesso!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Livro livro = new Livro();
        Console.Write("Título do livro: "); livro.Titulo = Console.ReadLine();
        Console.Write("Autor: "); livro.Autor = Console.ReadLine();

        Pessoa pessoa = new Pessoa();
        Console.Write("Nome da pessoa: "); pessoa.Nome = Console.ReadLine();

        Emprestimo emp = new Emprestimo();
        emp.Livro = livro;
        emp.Pessoa = pessoa;

        emp.Registrar();

        Console.Write("\nDeseja devolver agora? (s/n): ");
        if (Console.ReadLine().ToLower() == "s")
        {
            emp.Devolver();
        }

        Console.WriteLine($"\nSituação do livro '{livro.Titulo}': {(livro.Disponivel ? "Disponível" : "Emprestado")}");
    }
}