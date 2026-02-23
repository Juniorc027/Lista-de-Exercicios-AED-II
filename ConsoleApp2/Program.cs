using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Primeiros 30 números da sequência de Fibonacci:\n");

        long a = 0;
        long b = 1;

        Console.Write(a + " ");

        for (int i = 1; i < 30; i++)
        {
            Console.Write(b + " ");

            long proximo = a + b;
            a = b;
            b = proximo;
        }

        Console.WriteLine("\n\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}