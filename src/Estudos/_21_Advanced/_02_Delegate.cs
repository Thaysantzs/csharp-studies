using System;
namespace Advaced;

public class DelegateApp
{
    public static void Main(string[] args)
    {
        Demo1();
        Demo2();
        Demo3();
    }

    // Demo1 -->

    public delegate void GreetDelegate(string name);
    static void FormalGreeting(string name) => Console.WriteLine($"Good day, {name}. It is a pleasure to meet you.");
    static void CasualGreeting(string name) => Console.WriteLine($"Hey {name}, What´s up?");
    static void ExcitedGreeting(string name) => Console.WriteLine($"{name}! Great to see you!");

    private static void Demo1()
    {
        GreetDelegate greetDelegate;
        Console.WriteLine("Enter your Name: ");
        string? name = Console.ReadLine();
        Console.Write("Greeting Type:\n 1: Formal\n 2. Casual\n 3. Excited\n Chosse greeting type: ");
        int Choice = int.Parse(Console.ReadLine());

        switch (Choice)
        {
            case 1: 
                greetDelegate = FormalGreeting;
                break;
            case 2: 
                greetDelegate = CasualGreeting;
                break;
            case 3:
                greetDelegate = ExcitedGreeting;
                break;
            default:
                Console.WriteLine("Invalid choice, defaulting to formal");
                greetDelegate = FormalGreeting;
                break;
        }

        greetDelegate(name);
    }

    // Demo 2

    public delegate void AttackDelegate(string target);
    static void SwordAttack(string target) => Console.WriteLine($"You slash {target} with a sword!");
    static void MagicAttack(string target) => Console.WriteLine($"You cast a fireball spell at {target}!");
    static void RangedAttack(string target) => Console.WriteLine($"You shoot an arrow at {target}!");

    private static void Demo2()
    {
        Console.WriteLine("Enter your target: ");
        string? target = Console.ReadLine();
        Console.Write("Wich atacks you want to use ? (S => Sword) - (M => Magic) - (R => Ranged) - (H => Heal)");
        string? selectedAttacks = Console.ReadLine().ToUpper();
        AttackDelegate attack = null;

        if (selectedAttacks.Contains('S'))
        {
            attack += SwordAttack;
        }
        if (selectedAttacks.Contains('M'))
        {
            attack += MagicAttack;
        }
        if (selectedAttacks.Contains('R'))
        {
            attack += RangedAttack;
        }

        attack(target);
    }

    // Demo 3

    delegate void CharacterAction(string target);

    static void Heal(string target) => Console.WriteLine($"You heal {target} with a potion!");

    static void PerformAction(string target, CharacterAction action) => action(target);

    private static void Demo3()
    {
        string enemy = "Gobblin";
        string ally = "Teammate";

        // Perform actions on enemy
        CharacterAction actions = SwordAttack;
        actions += MagicAttack;
        actions += RangedAttack;
        PerformAction(enemy, actions);

        // Perform actions on ally
        PerformAction(ally, Heal);
        
    }
}
