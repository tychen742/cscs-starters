using System;

class Program
{
    static void Main()
    {
        string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cscs-walk-" + Guid.NewGuid());
        System.IO.Directory.CreateDirectory(folder);
        string path = System.IO.Path.Combine(folder, "record.txt");
        try
        {
            using (var writer = new System.IO.StreamWriter(path))
            {
                writer.WriteLine("TRAIN,12");
                // TODO: move reading after this writer scope.
                using (var reader = new System.IO.StreamReader(path))
                {
                    Console.WriteLine(reader.ReadLine());
                }
            }
        }
        finally
        {
            System.IO.Directory.Delete(folder, true);
        }
    }

}
