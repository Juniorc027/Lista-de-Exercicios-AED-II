//Determine o	número	de	dígitos	de	um	número	informado
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite um número inteiro: ");
        int numero = int.Parse(Console.ReadLine());
        int contador = 0;
        int valor = Math.Abs(numero);

        if (valor == 0)
        {
            contador = 1;
        }
        else
        {
            while (valor > 0)
            {
                valor = valor / 10;
                contador++;
            }
        }
        Console.WriteLine($"Tem {contador} dígito(s).");
    }