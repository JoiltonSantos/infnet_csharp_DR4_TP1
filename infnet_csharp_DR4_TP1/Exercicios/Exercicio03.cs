namespace infnet_csharp_DR4_TP1.Exercicios;

public static class Exercicio03
{
    public static void Executar()
    {
        Func<double, double, double> calcularArea = (base_, altura) => base_ * altura;

        Console.Write("Digite a base do retângulo: ");
        double base_ = double.Parse(Console.ReadLine()!);

        Console.Write("Digite a altura do retângulo: ");
        double altura = double.Parse(Console.ReadLine()!);

        Console.WriteLine($"Área: {calcularArea(base_, altura)}");
    }
}
