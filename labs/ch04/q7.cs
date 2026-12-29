using System;

class Program
{
    static void Main()
    {
        int remaining = 3;
        while (remaining > 0)
        {
            Console.WriteLine(remaining);
            break; // TODO: replace this temporary stop with the progress update.
        }
        Console.WriteLine("Ready");
    }

}
