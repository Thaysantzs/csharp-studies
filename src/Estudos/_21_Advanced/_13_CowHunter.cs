using System;
using System.Net;
using System.Text;
using System.Text.Unicode;

namespace async;


public class CowHunterGame
{
    public static async Task Main(string[] args)
    {
        CowHunter game = new CowHunter();
        game.Start();
        Console.SetCursorPosition(0, 21);
    }
}

public class CowHunter
{
    public static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1,1);
    public static readonly Random random = new Random();
    // Build the map
    public const int MAP_WIDTH = 40;
    public const int MAP_HEIGHT = 20;
    public const string FLOOR = "░";
    public const string WALL = "▓";
    public const string PI = "π";
    private string[,] Map;

    // PLayer and Monsters
    public const string PLAYER = "☻";
    public int playerX = MAP_WIDTH / 2;
    public int playerY = MAP_HEIGHT / 2;
    public const string MONSTER = "∞";
    public const int NUMBER_OF_MONSTERS = 4;

    // Points
    public int PI_HUNTER_POINTS;

    public void Start()
    {
        Console.Clear();
        Console.OutputEncoding = Encoding.UTF8;

        InitializerMap();
        Runner();
    }

    private void Runner()
    {
        while (PI_HUNTER_POINTS > 0)
        {
            var caracter = Console.ReadKey(true).KeyChar.ToString();
            (int left, int top) =Console.GetCursorPosition();

            if(caracter.ToLower() == "w")
            {
                if(playerY > 0 && Map[playerX, playerY - 1] != WALL)
                {
                    if(Map[playerX, playerY - 1] == PI)
                    {
                        Map[playerX, playerY - 1] = PLAYER;
                        PI_HUNTER_POINTS--;
                    }

                    playerY--;
                    Map[playerX, playerY + 1] = FLOOR;
                    Console.SetCursorPosition(playerX, playerY + 1);
                    Console.Write(FLOOR);
                    Map[playerX, playerY] = PLAYER;
                    Console.SetCursorPosition(playerX,playerY);
                    Console.Write(PLAYER);
                }

                if(playerX > 0 && playerX < 39 && playerY > 0 && playerY < 19)
                {
                    if(Map[playerX, playerY - 1] == MONSTER || Map[playerX, playerY + 1] == MONSTER || Map[playerX - 1, playerY] == MONSTER || Map[playerX + 1, playerY] == MONSTER)
                    {
                        break;
                    }
                }
            }

            if(caracter.ToLower() == "s")
            {
                if(playerY < MAP_HEIGHT - 1  && Map[playerX, playerY + 1] != WALL)
                {
                    if(Map[playerX, playerY + 1] == PI)
                    {
                        Map[playerX, playerY + 1] = PLAYER;
                        PI_HUNTER_POINTS--;
                    }

                    playerY++;
                    Map[playerX, playerY - 1] = FLOOR;
                    Console.SetCursorPosition(playerX, playerY - 1);
                    Console.Write(FLOOR);
                    Map[playerX, playerY] = PLAYER;
                    Console.SetCursorPosition(playerX,playerY);
                    Console.Write(PLAYER);
                }

                if(playerX > 0 && playerX < 39 && playerY > 0 && playerY < 19)
                {
                    if(Map[playerX, playerY + 1] == MONSTER ||  Map[playerX, playerY - 1] == MONSTER || Map[playerX - 1, playerY] == MONSTER || Map[playerX + 1, playerY] == MONSTER)
                    {
                        break;
                    }
                }
            }

            if(caracter.ToLower() == "a")
            {
                if(playerX > 0 && Map[playerX - 1, playerY] != WALL)
                {
                    if(Map[playerX - 1, playerY] == PI)
                    {
                        Map[playerX - 1, playerY] = PLAYER;
                        PI_HUNTER_POINTS--;
                    }

                    playerX--;
                    Map[playerX + 1, playerY] = FLOOR;
                    Console.SetCursorPosition(playerX + 1, playerY);
                    Console.Write(FLOOR);
                    Map[playerX, playerY] = PLAYER;
                    Console.SetCursorPosition(playerX,playerY);
                    Console.Write(PLAYER);
                }

                if(playerX > 0 && playerX < 39 && playerY > 0 && playerY < 19)
                {
                    if(Map[playerX - 1, playerY] == MONSTER || Map[playerX + 1, playerY] == MONSTER || Map[playerX, playerY - 1] == MONSTER || Map[playerX, playerY + 1] == MONSTER)
                    {
                        break;
                    }
                    
                }

            }

            if(caracter.ToLower() == "d")
            {
                if (playerX  < MAP_WIDTH - 1 && Map[playerX + 1, playerY] != WALL)
                {
                    if(Map[playerX + 1, playerY] == PI)
                    {
                        Map[playerX + 1, playerY]  = PLAYER;
                        PI_HUNTER_POINTS--;
                    }
                    
                    playerX++;
                    Map[playerX - 1, playerY] = FLOOR;
                    Console.SetCursorPosition(playerX - 1, playerY);
                    Console.Write(FLOOR);
                    Map[playerX, playerY] = PLAYER;  
                    Console.SetCursorPosition(playerX,playerY);
                    Console.Write(PLAYER);
                }

               if(playerX > 0 && playerX < 39 && playerY > 0 && playerY < 19)
                {
                    if(Map[playerX + 1, playerY] == MONSTER || Map[playerX - 1, playerY] == MONSTER || Map[playerX, playerY - 1] == MONSTER || Map[playerX, playerY + 1] == MONSTER)
                    {
                        break;
                    }
                }
            }
        }
    }

    private void InitializerMap()
    {
        Map = new string[MAP_WIDTH, MAP_HEIGHT];

        // Row
        for(int i = 0; i < MAP_WIDTH; i++)
        {
            // Collum
            for(int j = 0; j < MAP_HEIGHT; j++)
            {
                // Sorted the positions of elements
                var position = random.Next(0, 100 + 1);

                if(position < 15)
                {
                    Map[i, j] = WALL;
                }else if(position > 15 && position <= 90)
                {
                    Map[i, j] = FLOOR;
                }
                else
                {
                    Map[i, j] = PI;
                    PI_HUNTER_POINTS++;
                }
            }
        }

        // Draw the map in Console
        DrawMap();
    }

    private async Task DrawMap()
    {
        for(int col = 0; col < MAP_HEIGHT; col++)
        {
            for(int row = 0; row < MAP_WIDTH; row++)
            {
                Console.Write(Map[row, col]);
            }
            Console.WriteLine();
        }

        // SpawPLayer
        SpawPlayer();

        // SpawMonster
        SpawMonster(NUMBER_OF_MONSTERS);
    }

    private void SpawPlayer()
    {
        if(Map[playerX, playerY] == PI)
        {
            PI_HUNTER_POINTS--;
        }
        Console.SetCursorPosition(playerX, playerY);
        Console.Write(PLAYER);
    }

    private async Task SpawMonster(int numberMonster)
    {
        var tasks = new List<Task>();

        for(int i = 0; i < numberMonster; i++)
        {
            tasks.Add(AddMonster());
        }

        await Task.WhenAll(tasks);
    }

    private async Task AddMonster()
    {
        int left, top;

        await semaphore.WaitAsync();
        try
        {
            left = random.Next(0, 40);
            top = random.Next(0, 20);

            if(Map[left, top] == PI)
            {
                Map[left, top] = MONSTER;
                PI_HUNTER_POINTS--;
            }

            Console.SetCursorPosition(left, top);
            Console.Write(MONSTER);
        }
        finally
        {
            semaphore.Release();
        }

        await loopMonster(left,top);
    }

    private async Task loopMonster(int left, int top)
    {
        while (true)
        {
            int nextLeft, nextTop;

            await semaphore.WaitAsync();
            try
            {
                nextLeft = left + random.Next(-1, 2);
                nextTop = top + random.Next(-1, 2);

                nextLeft = nextLeft < 0 ? 0 : nextLeft > 39 ? 39 : nextLeft;
                nextTop = nextTop < 0 ? 0 : nextTop > 19 ? 19 : nextTop;
            }
            finally
            {
                semaphore.Release();
            }

            if(Map[nextLeft, nextTop] != WALL && Map[nextLeft, nextTop] != PI)
            {
                await semaphore.WaitAsync();
                try
                {
                    Map[left, top] = FLOOR;
                    Console.SetCursorPosition(left, top);
                    Console.Write(FLOOR);

                    left = nextLeft;
                    top = nextTop;

                    Map[left, top] = MONSTER;
                    Console.SetCursorPosition(left, top);
                    Console.Write(MONSTER);
                }
                finally
                {
                    semaphore.Release();
                }
                
                await Task.Delay(200);
            }
        }
    }
}