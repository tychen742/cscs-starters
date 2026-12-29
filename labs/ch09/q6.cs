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
            File.WriteAllText(Path.Combine(workspace, "sales.txt"), "120\n85\nN/A\n\n42\n4O\n230\n");

            static int SumSales(string fileName, out int skipped)
            {
                skipped = 0;
                int total = 0;

                // Your code starts here.



                // Your code ends here.

                return total;
            }

            foreach (string fileName in new[] { "sales.txt", "sales_old.txt" })
            {
                int total = SumSales(Path.Combine(workspace, fileName), out int skipped);
                if (total < 0)
                {
                    Console.WriteLine($"{fileName}: file not found");
                }
                else
                {
                    Console.WriteLine($"{fileName}: total ${total}, skipped {skipped} bad line(s)");
                }
            }
        }
        finally
        {
            Directory.Delete(workspace, recursive: true);
        }
    }
}
