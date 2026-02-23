using System;

class Animal
{
    public string Nome;
    public string Tipo;

    public void Exibir()
    {
        Console.WriteLine($"{Nome} - {Tipo}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Animal[] animais = new Animal[5];
        int cachorros = 0, gatos = 0, peixes = 0;

        Console.WriteLine("Cadastro de 5 animais de estimação\n");

        for (int i = 0; i < 5; i++)
        {
            animais[i] = new Animal();

            Console.Write($"Nome do animal {i + 1}: ");
            animais[i].Nome = Console.ReadLine();

            Console.Write("Tipo (cachorro / gato / peixe): ");
            string tipoDigitado = Console.ReadLine().ToLower();

            if (tipoDigitado == "cachorro" || tipoDigitado == "gato" || tipoDigitado == "peixe")
            {
                animais[i].Tipo = tipoDigitado;
            }
            else
            {
                animais[i].Tipo = "peixe";
            }

            if (animais[i].Tipo == "cachorro") cachorros++;
            else if (animais[i].Tipo == "gato") gatos++;
            else peixes++;

            Console.WriteLine();
        }

        Console.WriteLine($"Cachorros: {cachorros}");
        Console.WriteLine($"Gatos    : {gatos}");
        Console.WriteLine($"Peixes   : {peixes}");

        Console.WriteLine("\nLista dos animais:");
        for (int i = 0; i < 5; i++)
        {
            animais[i].Exibir();
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}