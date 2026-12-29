using System;

class Program
{
    static void Main()
    {
        string readings = "ABX";
        int index = 0;
        while (index < readings.Length)
        {
            Console.WriteLine($"Accepted: {readings[index]}");
            index++;
        }
    }

}
