using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        string workspace = Path.Combine(Path.GetTempPath(), "cscs-sales-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workspace);
        try
        {
            File.WriteAllText(Path.Combine(workspace, "orders.txt"),
            "café,3,5\n" +
            "Muffin, 2 ,3\n" +
            "Espresso,two,4\n" +
            "Mocha,1,6\n" +
            " ,2,3\nZero,0,5\nDebt,1,-2\n");

            int revenue = 0;
            using (var reader = new StreamReader(Path.Combine(workspace, "orders.txt"), Encoding.UTF8))
            using (var writer = new StreamWriter(Path.Combine(workspace, "report.txt"), false, new UTF8Encoding(false)))
            {

                // Your code starts here.



                // Your code ends here.

            }
        }
        finally
        {
            Directory.Delete(workspace, recursive: true);
        }
    }
}
