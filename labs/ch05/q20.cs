// exercise-id: cscs-methods-connected-lab-5
using System;

class Program
{
    static void Main()
    {
        string raw = " desk-1042 ";
        string zero = "DESK-1042: ticket 1042, cost 0";
        string three = "DESK-1042: ticket 1042, cost 17";
        string four = "DESK-1042: ticket 1042, cost 21";
        string shipment = "SHIP-0007: ticket 0007, cost 9";
        Console.WriteLine(zero == "DESK-1042: ticket 1042, cost 0");
        Console.WriteLine(three == "DESK-1042: ticket 1042, cost 17");
        Console.WriteLine(four == "DESK-1042: ticket 1042, cost 21");
        ShowReport(four);
        ShowReport(shipment);
        Console.WriteLine(raw == " desk-1042 ");
    }
    // Your code starts here.
    static void ShowReport(string report)
    {
        // TODO: display the supplied report once.
    }
    // Your code ends here.
}
