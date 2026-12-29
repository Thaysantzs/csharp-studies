using System;
namespace Collections;

public class StackApp
{
    public static void Main(string[] args)
    {
        var stack = new Stack<string>();

        stack.Push("Fourth");
        stack.Push("Third");
        stack.Push("Second");
        stack.Push("Frist");

        Console.WriteLine(stack.Count);

        var item = stack.Pop();
        Console.WriteLine(item);

        Console.WriteLine(stack.Peek());

        while(stack.Count > 0)
        {
            Console.WriteLine(stack.Pop());
        }
    }
}