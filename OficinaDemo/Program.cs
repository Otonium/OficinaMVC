using System;

// Classe abstrata: define os dados e um método que precisa ser implementado
public abstract class Veiculo
{
    public string Modelo { get; set; }   // atributo: modelo
    public int Ano { get; set; }         // atributo: ano

    // Método abstrato: a classe filha obrigatoriamente implementa
    public abstract decimal CalcularRevisao();

    // Método comum: pode ser usado por todas as subclasses
    public void ExibirResumo()
    {
        Console.WriteLine($"Veículo: {Modelo} ({Ano}) - Custo revisão: R$ {CalcularRevisao():0.00}");
    }
}

// Carro herda de Veiculo e implementa o cálculo
public class Carro : Veiculo
{
    public override decimal CalcularRevisao()
    {
        return 500m; // R$ 500 fixo
    }
}

// Moto herda de Veiculo e implementa o cálculo
public class Moto : Veiculo
{
    public override decimal CalcularRevisao()
    {
        return 300m; // R$ 300 fixo
    }
}

class Program
{
    static void Main()
    {
        // Criar instâncias e preencher dados
        Carro carro = new Carro { Modelo = "Gol", Ano = 2018 };
        Moto moto = new Moto { Modelo = "CG 160", Ano = 2020 };

        // Exibir resumo usando o método comum
        carro.ExibirResumo();
        moto.ExibirResumo();

        Console.WriteLine("Aperte ENTER para sair...");
        Console.ReadLine();
    }
}
