using System;

class Veiculo
{
    public int qtdOcupantes;
    public int qtdRodas;
    public float capacidadeTanque;      // litros
    public float nivelTanque;           // percentual 0-100
    public float consumoMedio;          // km/l
    public float quilometragem;         // km atual
    public float autonomia;             // km restantes

    public float Quilometragem
    {
        get { return quilometragem; }
        set
        {
            if (value > 999999)
            {
                Console.WriteLine("Aviso: Limite maximo de 999.999 km atingido");
                quilometragem = 999999;
            }
            else if (value < 0)
            {
                quilometragem = 0;
            }
            else
            {
                quilometragem = value;
            }
        }
    }

    public float ConsumoMedio
    {
        get { return consumoMedio; }
        set
        {
            if (value > 0)
            {
                consumoMedio = value;
            }
            else
            {
                Console.WriteLine("Consumo médio deve ser maior que zero!");
            }
        }
    }

    public void CalcularAutonomia()
    {
        float litrosAtuais = (nivelTanque / 100f) * capacidadeTanque;
        autonomia = litrosAtuais * consumoMedio;
    }
}

class Carro : Veiculo
{
    public string modelo;
    public int portas;

    public Carro()
    {
        modelo = "Kwid";
        portas = 4;
        qtdOcupantes = 5;
        qtdRodas = 4;
        capacidadeTanque = 40;
        nivelTanque = 50;
        ConsumoMedio = 10;
        Quilometragem = 0;    
        CalcularAutonomia();
    }

    public Carro(string mod, int qtdPortas, int ocupantes, int rodas, float tanqueMax, float nivel, float consumo, float kmInicial)
    {
        modelo = mod;
        portas = qtdPortas;
        qtdOcupantes = ocupantes;
        qtdRodas = rodas;
        capacidadeTanque = tanqueMax;
        nivelTanque = nivel;
        ConsumoMedio = consumo;
        Quilometragem = kmInicial;
        CalcularAutonomia();
    }

    public float Percorrer(float km)
    {
        if (km <= 0)
        {
            Console.WriteLine("Não dá pra percorrer 0 ou negativo.");
            return Quilometragem;
        }

        if (km > autonomia)
        {
            Console.WriteLine($"Não tem combustível suficiente! Autonomia: {autonomia:F1} km");
            Console.WriteLine($"Percorrendo só {autonomia:F1} km...");
            km = autonomia;
        }

        Quilometragem += km;

        float litrosGastos = km / ConsumoMedio;
        float percentualGasto = (litrosGastos / capacidadeTanque) * 100;
        nivelTanque -= percentualGasto;

        if (nivelTanque < 0) nivelTanque = 0;

        CalcularAutonomia();

        Console.WriteLine($"Percorreu {km:F1} km");
        Console.WriteLine($"Quilometragem atual: {Quilometragem:F0} km");
        Console.WriteLine($"Nível do tanque: {nivelTanque:F1}%");
        Console.WriteLine($"Autonomia restante: {autonomia:F1} km");

        return Quilometragem;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Carro carro = new Carro();  // sempre usa o padrão Kwid

        Console.WriteLine("=== Carro padrão ===");
        Console.WriteLine($"Modelo: {carro.modelo}");
        Console.WriteLine($"Portas: {carro.portas}");
        Console.WriteLine($"Ocupantes: {carro.qtdOcupantes}");
        Console.WriteLine($"Rodas: {carro.qtdRodas}");
        Console.WriteLine($"Tanque: {carro.capacidadeTanque} L ({carro.nivelTanque}%)");
        Console.WriteLine($"Consumo médio: {carro.ConsumoMedio:F1} km/l");
        Console.WriteLine($"Quilometragem inicial: {carro.Quilometragem:F0} km");
        Console.WriteLine($"Autonomia inicial: {carro.autonomia:F1} km");

        Console.Write("\nQuantos km quer percorrer? ");
        if (float.TryParse(Console.ReadLine(), out float km))
        {
            carro.Percorrer(km);
        }
        else
        {
            Console.WriteLine("Valor inválido. Usando 0 km.");
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}