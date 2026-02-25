using infnet_csharp_DR4_TP1.Exercicios;

while (true)
{
    Console.Clear();
    Console.WriteLine("1.  Delegate personalizado para descontos");
    Console.WriteLine("2.  Ações multilíngues com Action<string>");
    Console.WriteLine("3.  Cálculo de área utilizando Func");
    Console.WriteLine("4.  Monitoramento de temperatura com evento personalizado");
    Console.WriteLine("5.  Notificação de conclusão de download com eventos");
    Console.WriteLine("6.  Sistema de registro com Multicast Delegate");
    Console.WriteLine("7.  Garantia de robustez em invocação de delegates");
    Console.WriteLine("11. Manipulação de strings com delegates encadeados");
    Console.WriteLine("0.  Sair");
    Console.WriteLine("=============================");
    Console.Write("Escolha o exercício: ");

    string opcao = Console.ReadLine()!;
    Console.Clear();

    switch (opcao)
    {
        case "1": Exercicio01.Executar(); break;
        case "2": Exercicio02.Executar(); break;
        case "3": Exercicio03.Executar(); break;
        case "4": Exercicio04.Executar(); break;
        case "5": Exercicio05.Executar(); break;
        case "6": Exercicio06.Executar(); break;
        case "7": Exercicio07.Executar(); break;
        case "11": Exercicio11.Executar(); break;
        case "0": return;
        default: Console.WriteLine("Opção inválida."); break;
    }

    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu.");
    Console.ReadKey();
}
