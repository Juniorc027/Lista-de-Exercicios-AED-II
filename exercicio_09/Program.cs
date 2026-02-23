//Determine a	saída	do seguinte	programa:
public class Loop
{
    public static void main(String[] args)
    {
        for (int i = 2; i <= 8; i = i + 2) // ---> i = 2,4,6,8 (Pois i começa em 2 e soma de 2 em 2)
        {
            for (int j = i; j <= 4; j++) // ---> j começa em i e vai ate 4, pois j tem que ser menor ou igual a 4
            {
                for (int k = 1; k <= j; k = k + i) // ---> k começa em 1, soma i a cada vez, até <= j
                {
                    System.out.println(i + ", " + j + ", " + k);
                }
            }
        }
    }
}

// SAIDA FINAL:
//2, 2, 1
//2, 3, 1
//2, 3, 3
//2, 4, 1
//2, 4, 3
//4, 4, 1
