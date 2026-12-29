using System;

class Program
{
    static void Main()
    {
        string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cscs-missing-" + Guid.NewGuid());
        System.IO.Directory.CreateDirectory(folder);
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }

}
