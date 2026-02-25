namespace infnet_csharp_DR4_TP1.Exercicios;

delegate decimal CalculateDiscount(decimal preco);

public static class Exercicio01
{
    static decimal AplicarDesconto(decimal preco) => preco * 0.9m;

    public static void Executar()
    {
        CalculateDiscount desconto = AplicarDesconto;

        Console.Write("Digite o preço original do produto: ");
        decimal preco = decimal.Parse(Console.ReadLine()!);

        Console.WriteLine($"Preço com 10% de desconto: {desconto(preco):C}");
    }
}