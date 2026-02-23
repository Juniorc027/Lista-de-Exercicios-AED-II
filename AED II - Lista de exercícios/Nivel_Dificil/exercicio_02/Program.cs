using System;

class Extrato
{
    public string data;
    public float valor;

    public Extrato(float v)
    {
        // Pega a data atual como string simples (sem DateTime complicado)
        data = "Data: " + DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year
               + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute;

        valor = v;
    }

    public void mostrar()
    {
        string tipomov = "";
        if (valor >= 0)
            tipomov = "Depósito";
        else
            tipomov = "Saque";

        Console.WriteLine(data + " - " + tipomov + " R$ " + valor);
    }
}

class Cartao
{
    public string num;
    public string val;

    public Cartao(string n, string va)
    {
        num = n;
        val = va;
    }
}

class Conta
{
    private string nomeCli;
    private string numConta;
    private float sal;
    private Extrato[] movs = new Extrato[1000];
    private int contMov = 0;
    private Cartao cartao;

    public Conta(string nom, string nc, float s)
    {
        nomeCli = nom;
        numConta = nc;
        sal = s;

        // adiciona o saldo inicial
        if (contMov < 1000)
        {
            movs[contMov] = new Extrato(s);
            contMov++;
        }
    }

    public void depositar(float v)
    {
        if (v > 0)
        {
            sal = sal + v;
            if (contMov < 1000)
            {
                movs[contMov] = new Extrato(v);
                contMov++;
            }
            Console.WriteLine("Depositou " + v);
        }
        else
        {
            Console.WriteLine("Não pode depositar valor negativo ou zero");
        }
    }

    public void sacar(float v)
    {
        if (v > 0 && v <= sal)
        {
            sal = sal - v;
            if (contMov < 1000)
            {
                movs[contMov] = new Extrato(-v);
                contMov++;
            }
            Console.WriteLine("Sacou " + v);
        }
        else
        {
            Console.WriteLine("Não tem saldo ou valor errado");
        }
    }

    public bool sacarComCartao(string ncart, string vcart, float v)
    {
        if (cartao == null)
        {
            Console.WriteLine("Não tem cartão nessa conta");
            return false;
        }

        if (cartao.num == ncart && cartao.val == vcart)
        {
            sacar(v);
            return true;
        }
        else
        {
            Console.WriteLine("Cartão errado");
            return false;
        }
    }

    public void colocaCartao(string n, string v)
    {
        cartao = new Cartao(n, v);
        Console.WriteLine("Cartao colocado");
    }

    public float pegaSaldo()
    {
        return sal;
    }

    public string pegaNumero()
    {
        return numConta;
    }

    public string pegaNome()
    {
        return nomeCli;
    }

    public void mostraTudo()
    {
        Console.WriteLine("Conta: " + numConta);
        Console.WriteLine("Nome: " + nomeCli);
        Console.WriteLine("Saldo agora: " + sal);

        Console.WriteLine("Movimentações:");
        if (contMov == 0)
        {
            Console.WriteLine("Nada ainda");
        }
        else
        {
            for (int x = 0; x < contMov; x++)
            {
                movs[x].mostrar();
            }
        }
        Console.WriteLine("---");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Conta c1 = new Conta("Joao", "111-1", 1000);
        Conta c2 = new Conta("Maria", "222-2", 500);
        Conta c3 = new Conta("Pedro", "333-3", 2000);

        c1.colocaCartao("1234 5678 9012 3456", "12/26");
        c2.colocaCartao("9876 5432 1098 7654", "06/27");

        Console.WriteLine("Testando operacoes");

        c1.depositar(300);
        c1.sacar(200);
        c2.depositar(600);
        c3.sacar(500);

        Console.WriteLine("Saque com cartao na conta 1");
        c1.sacarComCartao("1234 5678 9012 3456", "12/26", 150);

        Console.WriteLine("Tentando com cartao errado");
        c1.sacarComCartao("0000", "00/00", 100);

        Console.WriteLine("\nRelatorio final\n");

        c1.mostraTudo();
        c2.mostraTudo();
        c3.mostraTudo();

        Console.WriteLine("Acabou. aperta qualquer tecla");
        Console.ReadKey();
    }
}