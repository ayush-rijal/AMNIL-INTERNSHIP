using System;

class Program
{
    static void Main()
    {
        DateTime today = DateTime.Now;
        DateTime birthDate = new DateTime(2004, 5, 15);

        // Subtracting two DateTimes gives a TimeSpan
        TimeSpan age = today - birthDate;

        Console.WriteLine("Whole Days (Days): " + age.Days);
        Console.WriteLine("Total Days (TotalDays): " + age.TotalDays);
        Console.WriteLine("Total Hours: " + age.TotalHours);
        Console.WriteLine("Total Minutes: " + age.TotalMinutes);

        // Example of adding and subtracting TimeSpans
        TimeSpan oneWeek = TimeSpan.FromDays(7);
        Console.WriteLine("Date after 1 week: " + today.Add(oneWeek));
        Console.WriteLine("Date before 1 week: " + today.Subtract(oneWeek));
    }
}
