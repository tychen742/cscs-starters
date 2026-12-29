using System;

class Program
{
    static void Main()
    {
        double weeklyPay = 1000.00;
        double rating = 3.8;
        double percent = 0;

        // Your code starts here.


        // Your code ends here.
        double bonus = weeklyPay * percent / 100;
        Console.WriteLine($"Rating {rating}: {percent}% bonus = ${bonus:F2}");
        Console.WriteLine($"Total pay: ${weeklyPay + bonus:F2}");
    }
}
