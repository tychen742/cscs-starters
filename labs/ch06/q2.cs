using System;

class Program
{
    static void Main()
    {
        Try(1);
        Try(500);
        Try(0);
        Try(501);
        Try(-3);
    }

    static int RequireQuantity(int quantity)
    {
        // Your code starts here.
        return quantity; // TODO: reject quantities outside 1 through 500
        // Your code ends here.
    }

    static void Try(int quantity)
    {
        try
        {
            Console.WriteLine($"accepted {RequireQuantity(quantity)}");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine($"rejected {quantity}: outside 1-500");
        }
    }
}
