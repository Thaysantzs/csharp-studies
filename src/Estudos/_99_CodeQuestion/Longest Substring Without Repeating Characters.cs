using System;
public class LongestCommonRefix
{
    public static void Main(string[] args)

    {
        string s =  "1R1T7";
        int c = LengthOfLongestSubstring(s);
    }

    private static int LengthOfLongestSubstring(string s)
    {
         if(s == null || s.Length == 0){
            return 0;
        }

        if(s.Length == 1){
            return 1;
        }

        int l = 0;
        int r = 0;
        int maxLength = 0;

        var dict = new Dictionary<char, int>();
        while(r < s.Length){
            char c = s[r];
            if(dict.ContainsKey(c)){
                l = Math.Max(l, dict[c] + 1);
            }
            dict[c] = r;
            maxLength = Math.Max(maxLength, r - l + 1);
            r++;
            
        }

        return maxLength;
    }
}