using System;

class Program
{
    static void Main()
    {
        int[,] sales = { { 10, 20 }, { 30, 40 } };
        int total = 0;
        for (int row = 0; row < sales.GetLength(0); row++)
        {
            for (int col = 0; col < sales.GetLength(1); col++)
            {
                total += sales[row, col];
            }
            Console.WriteLine($"Branch {row}: {total}");
        }
    }

}
