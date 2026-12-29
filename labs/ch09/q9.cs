using System;
using System.IO;

class Program
{
    static void Main()
    {
        string folder = Path.Combine(Path.GetTempPath(), "uppercase-" + Guid.NewGuid());
        Directory.CreateDirectory(folder);
        try {
            string inputPath = Path.Combine(folder, "input.txt"), outputPath = Path.Combine(folder, "output.txt");
            File.WriteAllText(inputPath, "Hello, World!\n\nOrder 42\n");
            using (StreamReader input = new StreamReader(inputPath))
            using (StreamWriter output = new StreamWriter(outputPath)) {
                string? line;
                // Your code starts here.
                // TODO: copy every line, including empty lines, in invariant uppercase.
                // Your code ends here.
            }
            Console.Write(File.ReadAllText(outputPath));
        }
        finally { Directory.Delete(folder, true); }
    }
}
