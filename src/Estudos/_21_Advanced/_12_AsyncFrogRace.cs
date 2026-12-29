using System;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Unicode;

namespace async;

public class FrogRaceApp
{
    public static async Task Main(string[] args)
    {
        // Start the frog race
        await race();
    }

    private static async Task race()
    {
        const int RACE_DISTANCE = 100; // Defines the race length

        Console.OutputEncoding = Encoding.UTF8;
        Console.Clear();
        Console.WriteLine("🐸 Welcome to the Frog Race! 🐸");
        Console.WriteLine($"RACE DISTANCE: {RACE_DISTANCE}");
        Console.WriteLine("".PadLeft(RACE_DISTANCE + 10, '=') + "🏁");

        var frogs = new ConcurrentBag<Frog>();

        for(int i = 1; i <= 5; i++)
        {
            frogs.Add(new Frog($"🐸 {i}", i, RACE_DISTANCE));
        }

        // Thread-safe queue to store the ranking in the order frogs finish
        var ranking = new ConcurrentQueue<Frog>();

        // Start all frogs' race tasks concurrently
        List<Task> raceTasks = frogs.Select(frog => frog.Race(ranking)).ToList();

        // Wait for all frogs to finish before proceeding
        await Task.WhenAll(raceTasks);

        // Move the cursor down to print final ranking
        Console.SetCursorPosition(0, frogs.Count + 3);
        Console.WriteLine($"\n🏁 Race Over! Final Ranking:");

        int position = 1;
        while(ranking.TryDequeue(out Frog finishedFrog))
        {
            // Print the final race results based on the actual finishing order
            Console.WriteLine($"#{position} => {finishedFrog.Name}");
            position++;
        }
    }
}

public class Frog
{
    public string? Name { get; set; } // Frog's name
    private int DistanceCovered { get; set; } // Track how far the frog has jumped
    private int ConsoleRow { get; set; } // Stores the row in which the frog's progress is displayed
    private int JumpeDelay { get; set; } // Time delay after each jump
    private int RaceDistance; // The total distance to complete the race
    private readonly Random? _random; // Each frog gets its own random instance
    public const int JUMP_DELAY_MIN = 200;
    public const int JUMP_DELAY_MAX = 800;
    public const int JUMP_DISTANCE_MIN = 1;
    public const int JUMP_DISTANCE_MAX = 5;

    private static readonly object consoleLock = new object(); // Look object for console synchronizayion


    public Frog(string name, int consoleRow, int raceDistance)
    {
        RaceDistance = raceDistance;
        Name = name;
        DistanceCovered = 0;
        ConsoleRow = consoleRow;

        // Each frog gets a unique random seed to ensure different behaviors
        _random = new Random(Guid.NewGuid().GetHashCode());

        // Initial random delay to add variation at the start of the race
        JumpeDelay = _random.Next(JUMP_DELAY_MIN,JUMP_DELAY_MAX);
    }

    public async Task Race(ConcurrentQueue<Frog> ranking)
    {
        while(DistanceCovered < RaceDistance)
        {
            int jump = _random.Next(JUMP_DISTANCE_MIN, JUMP_DISTANCE_MAX + 1);
            DistanceCovered += jump;  // Update the frog's position
            ShowProgress(); // Display updated progress on the console

           // Increase delay after each jump to make the race more unpredictable
           JumpeDelay = _random.Next(JUMP_DELAY_MIN, JUMP_DELAY_MAX);

            // "await Task.Delay(JumpDelay)" makes the frog pause asynchronously.
           // This means the frog's race continues in the background without blocking other frogs.
           await Task.Delay(JumpeDelay);
        }

        // When the frog reaches the finish line, add it to the ranking queue
        ranking.Enqueue(this);

        // Move the cursor to the frog's row and print the rank
        lock (consoleLock)
        {
            Console.SetCursorPosition(RaceDistance + 10, ConsoleRow + 2);
            Console.WriteLine($"#{ranking.Count}");
        }
    }

    private void ShowProgress()
    {
       // Set cursor to the frog's assigned row and display its progress
        lock (consoleLock)
        {
            Console.SetCursorPosition(0, ConsoleRow + 2);
            Console.Write($"{Name}: " + new string('-', Math.Min(DistanceCovered, RaceDistance)) + "🐸");
        }
    }
}