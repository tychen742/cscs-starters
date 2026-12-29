using System;

class Program
{
    static void Main()
    {
        CheckAccepted(1);
        CheckAccepted(500);
        CheckRejected(0);
        CheckRejected(501);
        CheckRejected(501);
        CheckRejected(0);
        Console.WriteLine("Regression checks complete.");
    }

    static int RequireQuantity(int quantity)
    {
        // Your code starts here.
        throw new NotImplementedException();
        // Your code ends here.
    }

    static void CheckAccepted(int quantity)
    {
        try
        {
            RequireQuantity(quantity);
            Console.WriteLine($"PASS accepted {quantity}");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine($"FAIL rejected {quantity}");
        }
    }

    static void CheckRejected(int quantity)
    {
        // Your code starts here.
        // TODO: create fresh acceptedLines = 0; validate before incrementing.
        // Report PASS rejected N; accepted lines: 0 only for the expected
        // exception with an unchanged counter. Report FAIL if accepted.
        // Your code ends here.
    }
}
