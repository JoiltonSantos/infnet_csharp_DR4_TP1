namespace infnet_csharp_DR4_TP1.Exercicios;

public static class Exercicio11
{
    static string ConverterParaMaiusculas(string texto) => texto.ToUpper();
    static string RemoverEspacos(string texto) => texto.Replace(" ", "");

    public static void Executar()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine()!;

        Console.Write("Digite o sobrenome: ");
        string sobrenome = Console.ReadLine()!;

        Func<string, string, string> concatenar = (n, s) => $"{n} {s}";
        string resultado = concatenar(nome, sobrenome);

        Func<string, string> transformar = ConverterParaMaiusculas;
        transformar += RemoverEspacos;

        foreach (Func<string, string> metodo in transformar.GetInvocationList())
            resultado = metodo(resultado);

        Console.WriteLine($"Resultado: {resultado}");
    }
}