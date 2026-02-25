namespace infnet_csharp_DR4_TP1.Exercicios;

public static class Exercicio02
{
    public static void Executar()
    {
        Action<string> boasVindasPortugues = nome => Console.WriteLine($"Bem-vindo, {nome}!");
        Action<string> boasVindasIngles = nome => Console.WriteLine($"Welcome, {nome}!");
        Action<string> boasVindasEspanhol = nome => Console.WriteLine($"¡Bienvenido, {nome}!");

        Console.Write("Escolha o idioma (portugues, ingles, espanhol): ");
        string idioma = Console.ReadLine()!;

        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine()!;

        Action<string> boasVindas = idioma switch
        {
            "ingles" => boasVindasIngles,
            "espanhol" => boasVindasEspanhol,
            _ => boasVindasPortugues
        };

        boasVindas(nome);
    }
}
