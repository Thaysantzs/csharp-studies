using System;
using System.Globalization;
using System.Net.Mail;
namespace DotNetApi;

public class DateTimeApp
{
    public static void Main(string[] args)
    {
        // Current date and time 
        DateTime now  = DateTime.Now;
        Console.WriteLine("Current Date and Time: " + now);

        // Specific date and time
        DateTime specificDate = new DateTime(2025, 5, 15, 14, 30, 0);
        Console.WriteLine("Specific Date: " + specificDate);

        // Formatting date:
        Console.WriteLine("Formatted Date: " + now.ToString("yyyy/MM/dd HH:mm:ss"));

        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
        Console.WriteLine("Brazil format: " + now.ToString());
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Console.WriteLine("US format: " + now.ToString());

        Console.WriteLine("Universal Time: " + now.ToUniversalTime());
        Console.WriteLine(now.DayOfWeek);
        Console.WriteLine(now.DayOfYear);
        Console.WriteLine(now.Year);
        Console.WriteLine(now.Month);
        Console.WriteLine(now.Day);
        Console.WriteLine(now.Minute);
        Console.WriteLine(now.Second);
        Console.WriteLine(now.Millisecond);

        // Date Arithmetic

        DateTime FutureDate = now.AddDays(10);
        Console.WriteLine("Ten days in the future " + FutureDate);

        
        DateTime pastDate = now.AddDays(-2);
        Console.WriteLine("Ten days in the future " + pastDate);

        DateTime twoHoursAgo = now.AddHours(-2);
        Console.WriteLine("Ten days in the future " + twoHoursAgo);

        // Diference between dates
        TimeSpan difference = FutureDate - now;
        Console.WriteLine("Days between now and future date: " + difference.Days);

        // Parsing a date string
        Console.WriteLine("Type a date using the format YYYY-MM-DD[ hh:mm:ss] = ");
        string? dateString = Console.ReadLine();
        DateTime parsedDate;
        if(DateTime.TryParse(dateString, out parsedDate))
        {
            Console.WriteLine("Parsed Date: " + parsedDate);
        }
        else
        {
            Console.WriteLine("Invalid Date Format");
        }

        DateTime utcNow = DateTime.UtcNow;
        Console.WriteLine("Current UTC Time: " + utcNow);

        // Comverting to different time zones
        TimeZoneInfo estZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
        DateTime estTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, estZone);
        Console.WriteLine("Eastern Time: " + estTime);

        Console.WriteLine("All timezones");
        Console.WriteLine("".PadLeft(80, '='));
        var timeZones = TimeZoneInfo.GetSystemTimeZones();
        foreach(TimeZoneInfo timeZone in timeZones)
        {
            Console.WriteLine($"{timeZone.Id} : {timeZone.DisplayName}");
        }
    }
}