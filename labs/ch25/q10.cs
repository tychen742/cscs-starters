using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] sizes =
        { 4, 6 };
        int target = 7;
        int[] best = Enumerable.Repeat(99, target + 1).ToArray();
        best[0] = 0;
        for (int amount = 1; amount <= target; amount++)
        {
            foreach (int size in sizes)
            {
                if (size <= amount)
                {
                    best[amount] = Math.Min(best[amount], best[amount - size] + 1);
                }
            }
        }

        Console.WriteLine(best[target]);
    }
}
