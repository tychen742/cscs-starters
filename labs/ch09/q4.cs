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
            File.WriteAllText(Path.Combine(workspace, "sales.txt"), "120\n85\n\n42\n   \n230\n");

            int total = 0;

            // Your code starts here.



            // Your code ends here.

            Console.WriteLine($"Total sales: ${total}");
        }
        finally
        {
            Directory.Delete(workspace, recursive: true);
        }
    }
}
