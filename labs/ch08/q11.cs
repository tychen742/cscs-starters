using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["refund"] = "Refunds are processed within 3 business days.",
            ["slow"] = "Try closing other programs and restarting the app.",
            ["crash"] = "Please update to the latest version and try again.",
            ["invoice"] = "You can download invoices from the Billing page.",
            ["password"] = "Use the Forgot Password link on the sign-in page."
        };

        string[] messages = { "The app is so slow today.", "Where is my INVOICE?", "Hello there!" };

        foreach (string message in messages)
        {
            string keyword = FindKeyword(message, responses);
            Console.WriteLine($"Customer: {message}");
            if (keyword != "")
            {
                Console.WriteLine($"Keyword: {keyword} -> {responses[keyword]}");
            }
            else
            {
                Console.WriteLine("No keyword found.");
            }
        }
    }

    static string FindKeyword(string message, Dictionary<string, string> responses)
    {
        // Your code starts here.



        // Your code ends here.

        return "";
    }
}
