using System;

class Program
{
    static void Main()
    {
        var replies = new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal) { ["refund"] = "Check the receipt" };
        Console.WriteLine(replies.TryGetValue("REFUND", out string reply) ? reply : "missing");
    }

}
