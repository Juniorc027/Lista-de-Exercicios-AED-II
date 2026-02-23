//Calcule a	série	de	Fibonacci	para	um	número	inteiro	não	negativo	informado	pelo	usuário.	
//A	 série	 de	 Fibonacci	 inicia	 com	 os	 números	 F0 =	 0 e	 F1 =	 1, e	 cada	 número	 posterior	
//equivale	à	soma	dos	dois	números	anteriores (Fn =	Fn-1 +	Fn-2).	Por	exemplo, caso	o	usuário	
//informe	o	número	9, o	resultado	seria:	0,	1,	1,	2,	3,	5,	8,	13,	21,	34.

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite um número inteiro não negativo: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Número inválido!");
            return;
        }

        int a = 0;
        int b = 1;

        Console.Write("Série de Fibonacci: ");

        for (int i = 0; i <= n; i++)
        {
            if (i == 0)
                Console.Write("0");
            else if (i == 1)
                Console.Write(", 1");
            else
            {
                int proximo = a + b;
                Console.Write(", " + proximo);
                a = b;
                b = proximo;
            }
        }

        Console.WriteLine();
    }
}