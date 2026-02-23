//Calcule a	 raiz	 quadrada	 aproximada	 de	 um	 número	 inteiro	 informado	 pelo	 usuário,
//respeitando	 o	 erro	 máximo	 também	 informado	 pelo	 usuário.	 Não	 utilize	 funções	
//predefinidas.

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite o número para calcular a raiz quadrada: ");
        double numero = double.Parse(Console.ReadLine());

        Console.Write("Digite o erro máximo permitido (ex: 0.001): ");
        double erro = double.Parse(Console.ReadLine());

        if (numero < 0)
        {
            Console.WriteLine("Não existe raiz real negativa.");
            return;
        }

        double baixo = 0;
        double alto = numero + 1;  // um valor maior que a raiz
        double meio;

        do
        {
            meio = (baixo + alto) / 2;
            double quadrado = meio * meio;

            if (quadrado > numero)
                alto = meio;
            else
                baixo = meio;

        } while ((alto - baixo) > erro);

        Console.WriteLine($"Raiz aproximada de {numero} = {meio:F6} (erro <= {erro})");
    }
}