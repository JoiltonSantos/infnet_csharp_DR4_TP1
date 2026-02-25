namespace infnet_csharp_DR4_TP1.Exercicios;

public static class Exercicio07
{
    public static void Executar()
    {
        var logger = new Logger();

        Action<string>? log = logger.LogToConsole;
        log += logger.LogToFile;
        log += logger.LogToDatabase;

        Console.Write("Digite a mensagem de log: ");
        string mensagem = Console.ReadLine()!;

        log?.Invoke(mensagem);

        Console.WriteLine("\nTestando com delegate nulo...");
        Action<string>? logNulo = null;
        logNulo?.Invoke(mensagem);
        Console.WriteLine("Nenhuma exceção gerada.");
    }
}