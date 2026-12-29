using System;
using System.Diagnostics.Metrics;
namespace async;

public class ExerciciosAsyncApp
{
    public static int contador = 0;
    // private static readonly object _lockObjeto = new();
    private static SemaphoreSlim semaphore = new SemaphoreSlim(1,1);
    public static async Task Main(string[] args)
    {
        var tasks = new Task[]
        {
            IncrementarContador(),
            IncrementarContador(),
        };

        await Task.WhenAll(tasks);

        Console.WriteLine($"Contador final: {contador}");
    }

    private static async Task IncrementarContador()
    {
        for(int i = 0; i < 1000; i++)
        {
            {
                await semaphore.WaitAsync();
                try
                {
                    contador++;
                }
                finally
                {
                    semaphore.Release();
                }
            }
        }
    }
}