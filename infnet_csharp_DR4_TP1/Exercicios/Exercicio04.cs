namespace infnet_csharp_DR4_TP1.Exercicios;

public class TemperatureSensor
{
    public event Action<double>? TemperatureExceeded;

    public void LerTemperatura(double temperatura)
    {
        if (temperatura > 100)
            TemperatureExceeded?.Invoke(temperatura);
    }
}

public static class Exercicio04
{
    public static void Executar()
    {
        var sensor = new TemperatureSensor();
        sensor.TemperatureExceeded += temperatura =>
            Console.WriteLine($"ALERTA: Temperatura {temperatura}ºC excedeu o limite!");

        while (true)
        {
            Console.Write("Digite a temperatura (ou 'sair'): ");
            string entrada = Console.ReadLine()!;
            if (entrada == "sair") break;
            sensor.LerTemperatura(double.Parse(entrada));
        }
    }
}
