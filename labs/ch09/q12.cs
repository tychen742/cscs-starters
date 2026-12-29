using System;
using System.IO;

class Program
{
    static void Main()
    {
        string workspace = Path.Combine(Path.GetTempPath(), "cscs-sales-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workspace);
        try
        {
            File.WriteAllText(Path.Combine(workspace, "orders.txt"),
            "Latte,3,5\n" +
            "Muffin, 2 ,3\n" +
            "Espresso,two,4\n" +
            "\n" +
            "Bagel,4\n" +
            "Mocha,1,6\n" +
            " ,2,3\nZero,0,5\nDebt,1,-2\n");

            int revenue = 0;
            using (var reader = new StreamReader(Path.Combine(workspace, "orders.txt")))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;

                    // Your code starts here.



                    // Your code ends here.
                }
            }

            Console.WriteLine($"Revenue: ${revenue}");
        }
        finally
        {
            Directory.Delete(workspace, recursive: true);
        }
    }
}
