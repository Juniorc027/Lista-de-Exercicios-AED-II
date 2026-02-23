//Construa a	tabela	de	multiplicação	de	números	de	1	a	10	(ex.:	1   x   1	=	1,  1	x	2	=	2, etc.).

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Tabuada de 1 até 10\n");

        for (int i = 1; i <= 10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.Write($"{i,2} x {j,2} = {i * j,3}   ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nFim da tabuada");
        Console.ReadKey();
    }
}