//Considere os	 programas	 a	 seguir, que	 leem um	 código	 repetidamente	 e	 imprimem o	
//código	lido	até	que	o	código	lido	seja	igual	a	-1.	O	código	-1	não	deve	ser	impresso.	
//a. Qual	das	duas	soluções	é	a	correta?	
//b. Como	a	solução	incorreta	poderia	ser	corrigida?

//A. Qual	das	duas	soluções	é	a	correta?

//O programa A está correto, pois no programa B ele sempre vai imprimir o codigo antes de verificar se é -1.
//Então se o usuario digitar -1 o programa vai imprimir "codigo: -1", mas o enunciado diz que -1 não deve ser impresso.


//B. Como corrigir a solução incorreta (Programa B)?

import java.util.Scanner;

public class Codigo
{
    public static void main(String[] args)
    {
        Scanner teclado = new Scanner(System.in);
        int codigo;

        do
        {
            System.out.print("Informe o código: ");
            codigo = teclado.nextInt();

            if (codigo != -1)
            {  // só imprime se não for -1
                System.out.println("Código: " + codigo);
            }
        } while (codigo != -1);
    }
}