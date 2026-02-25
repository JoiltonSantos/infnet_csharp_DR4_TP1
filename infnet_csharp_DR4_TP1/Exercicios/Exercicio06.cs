namespace infnet_csharp_DR4_TP1.Exercicios;

public class Logger
{
    public void LogToConsole(string mensagem) => Console.WriteLine($"[Console] {mensagem}");
    public void LogToFile(string mensagem) => Console.WriteLine($"[Arquivo] {mensagem}");
    public void LogToDatabase(string mensagem) => Console.WriteLine($"[Banco] {mensagem}");
}

public static class Exercicio06
{
    public static void Executar()
    {
        var logger = new Logger();

        Action<string> log = logger.LogToConsole;
        log += logger.LogToFile;
        log += logger.LogToDatabase;

        Console.Write("Digite a mensagem de log: ");
        string mensagem = Console.ReadLine()!;

        log(mensagem);
    }
}
