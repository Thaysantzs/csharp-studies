using System;

public class RomantoInteger
{
    public static void Main(string[] args)
    {
        string s = "III";
        string l = "LVIII";
        string m = "MCMXCIV";

        int sum = Solution(s);
        Console.WriteLine(sum);

        sum = Solution(l);
        Console.WriteLine(sum);

        sum = Solution(m);
        Console.WriteLine(sum);
    }

    private static int Solution(string s)
    {
        var roman = new Dictionary<char, int>{
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };

        int sum = 0;

        for(int i = 0; i <= s.Length - 1; i++)
        {
            
            if(i < s.Length - 1 && roman[s[i]] < roman[s[i + 1]])
            {
                sum += roman[s[i + 1]] - roman[s[i]];
                i++;
            }
            else
            {
                sum += roman[s[i]];
            }
        }
        return sum;
    }
}