//Crie um programa que imprima na tela um triângulo de “*”:
//*
//**
//***
//****

using System;

class Program
{
    static void Main(string[] args)
    {
        // Triângulo com 4 linhas
        for (int linha = 1; linha <= 4; linha++)
        {
            for (int asterisco = 1; asterisco <= linha; asterisco++)
            {
                Console.Write("*");
            }
            Console.WriteLine(); // pula para a próxima linha
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}