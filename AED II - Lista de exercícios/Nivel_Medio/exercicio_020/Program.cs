using System;

class Ponto
{
    public float X { get; set; }
    public float Y { get; set; }

    // Construtor sem parâmetros
    public Ponto()
    {
        X = 0;
        Y = 0;
    }

    // Construtor com X e Y
    public Ponto(float x, float y)
    {
        X = x;
        Y = y;
    }

    // Construtor por cópia
    public Ponto(Ponto outro)
    {
        X = outro.X;
        Y = outro.Y;
    }

    public void Exibir()
    {
        Console.WriteLine($"Ponto: ({X}, {Y})");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ponto p1 = new Ponto();                
        Ponto p2 = new Ponto(5.5f, -3.2f);     
        Ponto p3 = new Ponto(p2);

        Console.WriteLine("Ponto 1:");
        p1.Exibir();

        Console.WriteLine("\nPonto 2:");
        p2.Exibir();

        Console.WriteLine("\nPonto 3 (cópia do 2):");
        p3.Exibir();

        Console.ReadKey();
    }
}