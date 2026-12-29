using System;

class Program
{
    static void Main()
    {
        int acceptedLines = 0;

        ProcessLine("12");
        ProcessLine("12x");
        ProcessLine("0");
        Console.WriteLine($"Accepted lines: {acceptedLines}");

        static int RequireQuantity(int quantity)
        {
            // Your code starts here.
            throw new NotImplementedException();
            // Your code ends here.
        }

        void ProcessLine(string text)
        {
            // Your code starts here.
            // TODO: increment acceptedLines only after parsing and validation succeed
            int quantity = RequireQuantity(int.Parse(text));
            Console.WriteLine($"{quantity} x $4.25 = ${quantity * 4.25m:F2}");
            // Your code ends here.
        }
    }
}
