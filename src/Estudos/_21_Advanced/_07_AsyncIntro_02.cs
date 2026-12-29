using System;
using System.Diagnostics;

namespace async;

public class AsyncIntro02App
{
    public static async Task Main(string[] args)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        // Calling the all tasks at the same time
        Console.WriteLine("Executing the Tasks in Sync mode");
        await DosomethingAsync("Tasks 1", 1_000);
        await DosomethingAsync("Tasks 2", 2_000);
        await DosomethingAsync("Tasks 3", 3_000);
        await DosomethingAsync("Tasks 4", 4_000);
        Console.WriteLine($"Elapsed Time> {stopwatch.ElapsedMilliseconds} ms");

        stopwatch.Restart();

        // Starting all tasks at the same time
        Console.WriteLine("Execution the tasks in Async mode");
        var tasks = new Task<string>[]
        {
            DosomethingAsync("Tasks 1", 1_000),
            DosomethingAsync("Tasks 2", 2_000),
            DosomethingAsync("Tasks ", 3_000),
            DosomethingAsync("Tasks 4", 4_000),
        };

        await Task.WhenAll(tasks);

        Console.WriteLine($"Elapsed Time: {stopwatch.ElapsedMilliseconds} ms");

        Console.WriteLine("Starting the tasks dynamicslly");
        Random rnd = new Random();
        var newTasks = new List<Task<string>>();
        for(int i = 1; i <= 10; i++)
        {
            newTasks.Add(DosomethingAsync($"Taks {i}", 1_000 * rnd.Next(5)));
        }

        await Task.WhenAll(newTasks);

        Console.WriteLine("Acessing the return of all tasks");
        foreach(var task in newTasks)
        {
            Console.WriteLine($"Task Id : {task.Id}; Result: {task.Result}");
        }
    }

    private static async Task<string> DosomethingAsync(string action, int delay)
    {
        Console.WriteLine($"Starting: {action}; Delay: {delay}");
        await Task.Delay(delay); // Simulating something that would take time to complete
        Console.WriteLine($"Completed: {action}");
        return $"{action} result";
    }
}