using System;

class Program
{
    static void Main()
    {
        DateOnly due = new DateOnly(2026, 1, 31);
        due.AddDays(1);
        Console.WriteLine(due.ToString("yyyy-MM-dd"));
    }

}
