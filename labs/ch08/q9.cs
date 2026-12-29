using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["refund"] = "Refunds are processed within 5 business days.",
            ["slow"] = "Try closing other programs and restarting the app.",
            ["crash"] = "Please update to the latest version and try again.",
            ["invoice"] = "You can download invoices from the Billing page."
        };
    }
}
