//Faça um	 programa	 que	 calcule	 a	 área	 de	 uma	 figura	 geométrica.	 Aceite	 quatro	 tipos	 de	
//figura	geométrica:	quadrado, retângulo, triângulo	e	círculo.	Use	herança	e	polimorfismo.

using System;

abstract class FiguraGeometrica
{
    public abstract double CalcularArea();

    public void ExibirArea()
    {
        Console.WriteLine($"Área = {CalcularArea():F2}");
    }
}

class Quadrado : FiguraGeometrica
{
    private double lado;

    public double Lado { get => lado; set => lado = value; }

    public override double CalcularArea()
    {
        return lado * lado;
    }
}

class Retangulo : FiguraGeometrica
{
    private double largura;
    private double altura;

    public double Largura { get => largura; set => largura = value; }
    public double Altura { get => altura; set => altura = value; }

    public override double CalcularArea()
    {
        return largura * altura;
    }
}

class Triangulo : FiguraGeometrica
{
    private double bas;
    private double altura;

    public double Base { get => bas; set => bas = value; }
    public double Altura { get => altura; set => altura = value; }

    public override double CalcularArea()
    {
        return (bas * altura) / 2;
    }
}

class Circulo : FiguraGeometrica
{
    private double raio;

    public double Raio { get => raio; set => raio = value; }

    public override double CalcularArea()
    {
        return Math.PI * raio * raio;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Tipo de figura (quadrado / retangulo / triangulo / circulo): ");
        string tipo = Console.ReadLine().ToLower();

        FiguraGeometrica figura = null;

        if (tipo == "quadrado")
        {
            Quadrado q = new Quadrado();
            Console.Write("Lado: "); q.Lado = double.Parse(Console.ReadLine());
            figura = q;
        }
        else if (tipo == "retangulo")
        {
            Retangulo r = new Retangulo();
            Console.Write("Largura: "); r.Largura = double.Parse(Console.ReadLine());
            Console.Write("Altura: "); r.Altura = double.Parse(Console.ReadLine());
            figura = r;
        }
        else if (tipo == "triangulo")
        {
            Triangulo t = new Triangulo();
            Console.Write("Base: "); t.Base = double.Parse(Console.ReadLine());
            Console.Write("Altura: "); t.Altura = double.Parse(Console.ReadLine());
            figura = t;
        }
        else if (tipo == "circulo")
        {
            Circulo c = new Circulo();
            Console.Write("Raio: "); c.Raio = double.Parse(Console.ReadLine());
            figura = c;
        }
        else
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        Console.WriteLine("\nResultado:");
        figura.ExibirArea();
    }
}