// Exercise: Report a product code
using System;

class Program
{
    static void Main()
    {
        // Your code ends here.
        Console.WriteLine(ReportLine("  elec-1042-blk "));
        Console.WriteLine(ReportLine("OFFC-2210-WHT"));
        Console.WriteLine(ReportLine(" furn-0307-oak"));
    }

    // Your code starts here.
    static string NormalizeSku(string raw) { return raw; }

    static string SkuCategory(string sku) { return ""; }

    static string SkuNumber(string sku) { return ""; }

    static string ReportLine(string raw) { return ""; }
}
