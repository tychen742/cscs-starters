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
        var fallbacks = new List<string>
        {
            "Thanks for reaching out. Could you describe the problem in more detail?",
            "No other customer has reported this. What device are you using?",
            "Could you tell us when the problem started?",
            "A support specialist will follow up within one business day."
        };
        var messages = new List<string>
        {
            "VOID",
            "I want a refund, please.",
            "VOID",
            "VOID",
            "The dashboard is slow.",
            "Hi, I have a question.",
            "My app had a crash after the update.",
            "Nothing works!",
            "How do I reset my password?",
            "VOID"
        };

        // Your code starts here.

        // Your code ends here.

        int unmatched = 0;

        foreach (string message in messages)
        {
            Console.WriteLine($"Customer: {message}");

            // Your code starts here.



            // Your code ends here.
        }
    }

    static string FindKeyword(string message, Dictionary<string, string> responses)
    {
        // Your code starts here.
        throw new NotImplementedException();
        // Your code ends here.
    }
}
