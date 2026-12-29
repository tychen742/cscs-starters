using System;

class Program
{
    static void Main()
    {
        decimal balance = 8m;
        decimal interest = 0.80m;
        decimal scheduledPayment = 20m;
        decimal actualPayment = scheduledPayment;
        balance = balance + interest - actualPayment;
        Console.WriteLine($"Paid: {actualPayment:F2}; balance: {balance:F2}");
    }

}
