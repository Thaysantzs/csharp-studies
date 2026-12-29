using System;
namespace CodeQuestion.LinkedList;


public class LinkedListQuestion
{
    public static void Main(string[] args)
    {
        var list = new LinkedList<string>();
        var word = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        foreach(var item in word)
        {
            list.AddLast(item.ToString());
        }

        Console.Write("\nBefore Reverse: ");
        Print(list);

        ReverseLinkedList<string>(list);

        Console.Write("\nAfter  Reverse: ");
        Print<string>(list);
    }

    private static void Print<T>(LinkedList<T> list)
    {
        foreach(var item in list)
        {
            Console.Write($"{item} <-> ");
        }
    }

    private static void ReverseLinkedList<T>(LinkedList<T> list)
    {
        //    L 
        //                                                               R
        //   A <-> B <-> C <-> D <-> E <-> F <-> G <-> H <-> I <-> J <-> K
        //   K <-> J <-> I <-> H <-> G <-> F <-> E <-> D <-> C <-> B <-> A

        var left = list.First;
        var right = list.Last;
        var i = 0;

        while(i < list.Count/ 2)
        {
            var aux = left.Value;
            left.Value = right.Value;
            right.Value = aux;

            left = left.Next;
            right = right.Previous;
            i++;
        }
    }
}