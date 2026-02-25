namespace infnet_csharp_DR4_TP1.Exercicios;

public class DownloadManager
{
    public event Action? DownloadCompleted;

    public void IniciarDownload()
    {
        Console.WriteLine("Download iniciado...");
        Thread.Sleep(3000);
        DownloadCompleted?.Invoke();
    }
}

public static class Exercicio05
{
    public static void Executar()
    {
        var gerenciador = new DownloadManager();
        gerenciador.DownloadCompleted += () => Console.WriteLine("Download concluído!");
        gerenciador.IniciarDownload();
    }
}
