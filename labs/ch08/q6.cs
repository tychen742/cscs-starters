using System;

class Program
{
    static void Main()
    {
        var messages = new System.Collections.Generic.List<string> { "VOID", "VOID", "refund", "invoice" };
        for (int i = 0; i < messages.Count; i++)
        {
            if (messages[i] == "VOID")
            {
                messages.RemoveAt(i);
            }
        }
        Console.WriteLine(string.Join(",", messages));
    }

}
