//Faça um programa	de agenda	telefônica, com	as	classes	Agenda	e	Contato.

using System;

class Contato
{
    private string nome;
    private string telefone;
    private string email;

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public string Telefone
    {
        get { return telefone; }
        set { telefone = value; }
    }

    public void Exibir()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Telefone: {Telefone}");
        Console.WriteLine();
    }
}

class Agenda
{
    private Contato[] contatos = new Contato[5]; //limite 5 contatos
    private int quantidade = 0;

    public void Adicionar(Contato c)
    {
        if (quantidade < contatos.Length)
        {
            contatos[quantidade] = c;
            quantidade++;
            Console.WriteLine("Contato adicionado com sucesso.");
        }
        else
        {
            Console.WriteLine("Agenda cheia!");
        }
    }

    public void Listar()
    {
        if (quantidade == 0)
        {
            Console.WriteLine("Nenhum contato cadastrado.");
            return;
        }

        Console.WriteLine("\n--- Contatos cadastrados ---");
        for (int i = 0; i < quantidade; i++)
        {
            contatos[i].Exibir();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Agenda agenda = new Agenda();

        while (true)
        {
            Console.WriteLine("1 - Adicionar contato");
            Console.WriteLine("2 - Listar contatos");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            string op = Console.ReadLine();

            if (op == "0") break;
            if (op == "1")
            {
                Contato c = new Contato();

                Console.Write("Nome: ");
                c.Nome = Console.ReadLine();

                Console.Write("Telefone: ");
                c.Telefone = Console.ReadLine();

                agenda.Adicionar(c);
            }
            else if (op == "2")
            {
                agenda.Listar();
            }
        }
    }
}