using System;

class Retangulo
{
    public float Base { get; set; }
    public float Altura { get; set; }

    public float Area
    {
        get { return Base * Altura; }
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Base   : {Base:F2} cm");
        Console.WriteLine($"Altura : {Altura:F2} cm");
        Console.WriteLine($"Área   : {Area:F2} cm²");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Retangulo r = new Retangulo();

        Console.Write("Digite a base do retângulo (cm): ");
        r.Base = float.Parse(Console.ReadLine());

        Console.Write("Digite a altura do retângulo (cm): ");
        r.Altura = float.Parse(Console.ReadLine());

        Console.WriteLine("\nDados do retângulo:");
        r.ExibirDados();

        Console.ReadKey();
    }
}