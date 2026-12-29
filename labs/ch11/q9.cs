using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(new Product("  SKU-100001  ").Sku);
        try { new Product(" "); } catch (ArgumentException) { Console.WriteLine("Rejected"); }
    }
}

class Product
{
    public string Sku { get; }
    public Product(string sku)
    {
        throw new NotImplementedException();
    }
}
