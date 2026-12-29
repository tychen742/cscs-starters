using System;

class Program
{
    static void Main()
    {
        string[] branches = { "Downtown", "Airport", "Campus" };
        string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        int[,] sales = {
            { 1200,  950, 1100, 1300, 1650, 2100, 1800 },
            {  800,  870,  900,  950, 1020, 1100, 1250 },
            { 1500, 1450, 1400, 1350,  900,  600,  700 }
        };

        int rows = sales.GetLength(0);
        int cols = sales.GetLength(1);
    }
}
