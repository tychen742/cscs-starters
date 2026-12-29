using System;

class Program
{
    static void Main()
    {
        double rating = 4.8;
        if (rating >= 3.5)
        {
            Console.WriteLine("3%");
        }
        else if (rating >= 4.5)
        {
            Console.WriteLine("5%");
        }
        else
        {
            Console.WriteLine("0%");
        }
    }

}
