using System;

class Program
{
    static void Main()
    {
        int acceptedCount = 0;
        try
        {
            Accept(-1, ref acceptedCount);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Rejected");
        }
        Console.WriteLine($"Accepted: {acceptedCount}");
    }
    // Your code starts here.
    static void Accept(int quantity, ref int acceptedCount)
    {
        acceptedCount++;
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }
    }
    // Your code ends here.
}
