using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string folder=Path.Combine(Path.GetTempPath(),"cart-help-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            File.WriteAllText(Path.Combine(folder,"defaults.txt"),"Welcome to the cart\n\nGoodbye\n\nPlease tell us more\n");
            File.WriteAllText(Path.Combine(folder,"responses.txt"),"refund\nRefunds take three days\n\ninvoice\nDownload your invoice");
            using var defaults=new StreamReader(Path.Combine(folder,"defaults.txt"));
            Console.Write(ReadParagraph(defaults));
            string goodbye=ReadParagraph(defaults);
            List<string> fallbacks=GetParagraphs(defaults);
            using var source=new StreamReader(Path.Combine(folder,"responses.txt"));
            Dictionary<string,string> replies=GetDictionary(source);
            Console.Write(replies["REFUND"]);
            if(fallbacks.Count==0)throw new InvalidDataException("No fallback replies");
            var random=new Random(0);
            Console.Write(fallbacks[random.Next(fallbacks.Count)]);
            Console.Write(goodbye);
            using var empty=new StreamReader(new MemoryStream());
            Console.WriteLine($"empty paragraphs={GetParagraphs(empty).Count}");
        }
        finally { Directory.Delete(folder,true); }
    }

    static string ReadParagraph(StreamReader reader)
    {
        // Your code starts here.
        throw new NotImplementedException();
        // Your code ends here.
    }

    static List<string> GetParagraphs(StreamReader reader)
    {
        // Your code starts here.
        throw new NotImplementedException();
        // Your code ends here.
    }

    static Dictionary<string,string> GetDictionary(StreamReader reader)
    {
        // Your code starts here.
        throw new NotImplementedException();
        // Your code ends here.
    }
}
