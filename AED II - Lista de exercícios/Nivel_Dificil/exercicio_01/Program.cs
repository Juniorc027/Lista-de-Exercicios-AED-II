using System;

class Lampada
{
    private bool estaLigada;
    private float potencia;
    private float voltagem;
    private bool queimada;

    // Propriedade pública para acessar o estado "queimada" (somente leitura)
    public bool Queimada
    {
        get { return queimada; }
    }

    // Construtor
    public Lampada()
    {
        estaLigada = false;
        potencia = 60;
        voltagem = 220;
        queimada = false;
    }

    public void Ligar()
    {
        if (queimada)
        {
            Console.WriteLine("A lâmpada já está queimada e não pode ser ligada.");
            return;
        }

        Random random = new Random();
        if (random.NextDouble() < 0.15)
        {
            queimada = true;
            estaLigada = false;
            Console.WriteLine("A lâmpada queimou ao tentar ligar (15% de chance).");
        }
        else
        {
            estaLigada = true;
            Console.WriteLine("Lâmpada ligada com sucesso.");
        }
    }

    public void Desligar()
    {
        estaLigada = false;
        Console.WriteLine("Lâmpada desligada.");
    }

    public void AlterarPotencia(float novaPotencia)
    {
        if (novaPotencia > 0)
        {
            potencia = novaPotencia;
            Console.WriteLine($"Potência alterada para {novaPotencia} W.");
        }
        else
        {
            Console.WriteLine("Potência deve ser maior que zero.");
        }
    }

    public void AlterarVoltagem(float novaVoltagem)
    {
        if (novaVoltagem > 0)
        {
            voltagem = novaVoltagem;
            Console.WriteLine($"Voltagem alterada para {novaVoltagem} V.");
        }
        else
        {
            Console.WriteLine("Voltagem deve ser maior que zero.");
        }
    }

    public void ExibirEstado()
    {
        string estado = queimada ? "Queimada" : (estaLigada ? "Ligada" : "Desligada");
        Console.WriteLine($"Estado da lâmpada: {estado}");
        Console.WriteLine($"Potência: {potencia} W");
        Console.WriteLine($"Voltagem: {voltagem} V");
        Console.WriteLine("-----------------------------");
    }
}

class TesteLampada
{
    static void Main(string[] args)
    {
        Lampada lamp = new Lampada();

        Console.WriteLine("Estado inicial da lâmpada:");
        lamp.ExibirEstado();

        Console.WriteLine("\nTentando ligar a lâmpada...");
        lamp.Ligar();
        lamp.ExibirEstado();

        if (!lamp.Queimada)
        {
            Console.WriteLine("\nDesligando a lâmpada...");
            lamp.Desligar();
            lamp.ExibirEstado();

            Console.WriteLine("\nTentando ligar novamente...");
            lamp.Ligar();
            lamp.ExibirEstado();

            Console.WriteLine("\nAlterando potência para 100W...");
            lamp.AlterarPotencia(100);
            lamp.ExibirEstado();

            Console.WriteLine("\nAlterando voltagem para 110V...");
            lamp.AlterarVoltagem(110);
            lamp.ExibirEstado();
        }

        Console.WriteLine("\nTeste concluído. Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}