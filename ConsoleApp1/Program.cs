//Determine as raízes  de uma	 equação	 de	 2º	 grau:	 ax2 + bx + c = 0(recordar   que     o
//discriminante   Δ = b2 – 4ac, e   que a   raiz    r = (–b	± √Δ) / 2a)
using System;

namespace Lista_de_Exercícios_de_Programação_Orientada_a_Objetos
{
    class Exc01
    {
        static void Main(string[] args)
        {
            double a, b, c;
            double delta, raiz1, raiz2;

            Console.WriteLine("Cálculo das raízes de uma equação de 2º grau");

            Console.Write("Digite o valor de a: ");
            a = double.Parse(Console.ReadLine());

            Console.Write("Digite o valor de b: ");
            b = double.Parse(Console.ReadLine());

            Console.Write("Digite o valor de c: ");
            c = double.Parse(Console.ReadLine());

            delta = (b * b) - (4 * a * c);

            Console.WriteLine("Delta = " + delta);

            if (delta > 0)
            {
                raiz1 = (-b + Math.Sqrt(delta)) / (2 * a);
                raiz2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine("Duas raízes reais diferentes:");
                Console.WriteLine("x1 = " + raiz1);
                Console.WriteLine("x2 = " + raiz2);
            }
            else if (delta == 0)
            {
                raiz1 = -b / (2 * a);

                Console.WriteLine("Duas raízes reais iguais (raiz dupla):");
                Console.WriteLine("x = " + raiz1);
            }
            else
            {
                Console.WriteLine("Não existem raízes reais (delta negativo)");
            }

            Console.WriteLine("\nFim do programa");
            Console.ReadKey();
        }
    }
}