using System;
using System.Text;
namespace DotNetApi;

public class StringBuilderDemoApp
{
    public static void Main(string[] args)
    {
        string template = "ID: {_ID_}; Description: {_DESC_}; Price: {_PRICE_}";
        int id = 100;
        string description = "PlayStation 5";
        int price = 3500;

        var result = new StringBuilder(template);
        result
        .Replace("{_ID_}", id.ToString())
        .Replace("{_DESC_}", description)
        .Replace("{_PRICE_}", price.ToString());
        Console.WriteLine(result);

        var names = new StringBuilder("Thiago - Bruno");
        names.Insert(9, "Maisla - ");
        Console.WriteLine(names);

        names.Remove(0, "Thiago - ".Length);
        Console.WriteLine(names);

        Console.WriteLine(names[0]);
        Console.WriteLine(names[1]);
        Console.WriteLine(names[2]);
        Console.WriteLine(names[3]);
        Console.WriteLine(names[4]);
        Console.WriteLine(names[5]);

        var Tag = new StringBuilder();

        for (int i = 0; i < 10; i++)
        {
            Tag.Append("Thiago_Santzs - ");
        }
        Console.WriteLine(Tag);

        Tag.Clear();
        Console.WriteLine(Tag);
    }
}