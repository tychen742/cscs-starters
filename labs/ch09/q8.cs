using System;

class Program
{
    static void Main()
    {
        string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cscs-path-" + Guid.NewGuid());
        System.IO.Directory.CreateDirectory(folder);
        string inputPath = System.IO.Path.Combine(folder, "input.txt");
        System.IO.File.WriteAllText(inputPath, "Training");
        try
        {
            string outputPath = inputPath;
            string text = System.IO.File.ReadAllText(inputPath);
            System.IO.File.WriteAllText(outputPath, text.ToUpperInvariant());
            Console.WriteLine($"Source: {System.IO.File.ReadAllText(inputPath)}");
            Console.WriteLine($"Report: {System.IO.File.ReadAllText(outputPath)}");
        }
        finally
        {
            System.IO.Directory.Delete(folder, true);
        }
    }

}
