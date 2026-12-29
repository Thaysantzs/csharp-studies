using System;
namespace Collections;

public class SortedListApp
{
    public static void Main(string[] args)
    {
        var sortedList = new SortedList<int, string>();

        sortedList.Add(7, "Seven");
        sortedList.Add(8, "Eight");
        sortedList.Add(1, "One");
        sortedList.Add(6, "Six");
        sortedList.Add(3, "Three");
        sortedList.Add(4, "Four");
        sortedList.Add(2, "Two");
        sortedList.Add(5, "Five");

        foreach(var entry in sortedList)
        {
            Console.Write($"[{entry.Key} = {entry.Value}] ");
        }
        Console.WriteLine();

        Console.WriteLine(sortedList[1]);
        Console.WriteLine(sortedList[2]);
        Console.WriteLine(sortedList[3]);

        try
        {
            Console.WriteLine(sortedList[10]);
        }catch(Exception ex)
        {
            Console.WriteLine(ex);
        }
    }
}