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
            int[] registerTotals = { 120, 85, 42, 230 };

            // Your code starts here.



            // Your code ends here.
        }
        finally
        {
            Directory.Delete(workspace, recursive: true);
        }
    }
}
