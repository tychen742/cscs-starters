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
        var messages = new List<string>
        {
            "I want a refund, please.",
            "The dashboard is slow.",
            "Hi, I have a question.",
            "Why is the report so slow?",
            "Please send my invoice.",
            "Another crash this morning!",
            "Still slow after a restart.",
            "Nothing works!",
            "Can I get a refund for March?"
        };

        var demand = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        int unmatched = 0;

        // Your code starts here.
        // TODO: count and print demand and unmatched messages.
        // Your code ends here.
    }

    static string FindKeyword(string message, Dictionary<string, string> responses)
    {
        // Your code starts here.
        throw new NotImplementedException();
        // Your code ends here.
    }
}
