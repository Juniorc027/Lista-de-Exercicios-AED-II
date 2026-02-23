//Calcule a	distância	entre	dois	pontos	num espaço	de	3	dimensões.
using System;
class Program
{
    static void Main()
    {
        Console.Write("x1 y1 z1: ");
        string[] p1 = Console.ReadLine().Split();
        double x1 = double.Parse(p1[0]);
        double y1 = double.Parse(p1[1]);
        double z1 = double.Parse(p1[2]);

        Console.Write("x2 y2 z2: ");
        string[] p2 = Console.ReadLine().Split();
        double x2 = double.Parse(p2[0]);
        double y2 = double.Parse(p2[1]);
        double z2 = double.Parse(p2[2]);

        double d = Math.Sqrt(
            Math.Pow(x2 - x1, 2) +
            Math.Pow(y2 - y1, 2) +
            Math.Pow(z2 - z1, 2)
        );
        Console.WriteLine($"\nDistância = {d:F2}");
        Console.ReadKey();
    }
}