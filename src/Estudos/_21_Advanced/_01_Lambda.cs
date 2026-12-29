using System;
using System.Text;
namespace Advaced;

public class LambdaApp
{
    public static void Main(string[] args)
    {
        var power = (int _base, int _expoente) => Math.Pow(_base, _expoente);
        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"2^{i}  = {power(2, i)}");
        }

        var reverseString = (string input) =>{
            StringBuilder sb = new StringBuilder();
            foreach(var c in input)
            {
                sb.Insert(0, c);
            }

            return sb.ToString();
        };

        Console.WriteLine(reverseString("abcdefg"));
        Console.WriteLine(reverseString("I love conding"));
        Console.WriteLine(reverseString("I love you"));
        Console.WriteLine(reverseString("rotator"));
        Console.WriteLine(reverseString("madam"));
    }
}