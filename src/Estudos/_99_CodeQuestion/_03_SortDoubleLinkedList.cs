using System;
using System.Diagnostics.Metrics;
namespace CodeQuestion.LinkedList;

public class SortLinkedList
{
    public static void Main(string[] args)
    {
        // 0 <-> 1 <-> 0 <-> 1 <-> 1 <-> 1 <-> 2 <-> 0 <-> 1 <-> 2 <-> 2 <-> 2 <-> 0
        var list = Generate(10);
        SortedLinkedList(list);
        Print(list);
    }

    private static void Print<T>(LinkedList<T> list)
    {
        foreach(var item in list)
        {
            Console.Write($"{item} <-> ");
        }
    }

    private static void SortedLinkedList(LinkedList<int> list)
    {
        int[] counters = new int[3];

        foreach(var item in list)
        {
            counters[item]++;
        }

        var runner = list.First;

        for(int i = 0; i < counters.Length; i++)
        {
            for(int j = 0; j < counters[i]; j++)
            {
                runner?.Value = i;
                runner = runner?.Next;
            }
        }
    }

    private static LinkedList<int> Generate(int length)
    {
        Random rdn = new Random();

        var list = new LinkedList<int>();

        for (int i = 0; i < length; i++)
        {
            list.AddLast(rdn.Next(3));
        }

        return list;
    }
}