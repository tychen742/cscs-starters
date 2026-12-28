using System;
using System.Collections.Generic;
using System.Diagnostics;
using Store.Core.Contracts;
using Store.Core.Models;

namespace Store.Web
{
    /// <summary>
    /// Times the student's catalog at the real size (about 6,000 items) and at a
    /// synthetic 100,000 items, so the cost of each structure shows on the /perf page.
    /// The 100,000-item catalog repeats the real items with new IDs (THW-300000 and up)
    /// and "(synthetic)" in the description; it is not Thistlewood data.
    /// </summary>
    public static class PerfRunner
    {
        public const int LargeSize = 100_000;
        private const int Lookups = 1_000;
        private const int Searches = 20;
        private const string SearchKeyword = "gfci";

        public static List<object> Run(StoreData data)
        {
            List<Product> real = StoreData.ToProducts(data.Rows);
            List<Product> large = MakeLarge(real);
            return new List<object> { Measure("real", real), Measure("synthetic", large) };
        }

        private static object Measure(string label, List<Product> products)
        {
            Stopwatch clock = Stopwatch.StartNew();
            IProductCatalog catalog = StoreData.BuildCatalog(products);
            double buildMs = clock.Elapsed.TotalMilliseconds;

            Random random = new Random(20261121);
            string[] ids = new string[Lookups];
            for (int i = 0; i < Lookups; i++)
            {
                ids[i] = products[random.Next(products.Count)].ItemId;
            }

            clock.Restart();
            int found = 0;
            foreach (string id in ids)
            {
                if (catalog.FindById(id) != null)
                {
                    found++;
                }
            }
            double findMs = clock.Elapsed.TotalMilliseconds;

            clock.Restart();
            int matches = 0;
            for (int i = 0; i < Searches; i++)
            {
                matches = catalog.Search(SearchKeyword).Count;
            }
            double searchMs = clock.Elapsed.TotalMilliseconds;

            return new
            {
                label,
                size = catalog.Count,
                implementation = catalog.GetType().Name,
                buildMs = Math.Round(buildMs, 2),
                lookups = Lookups,
                found,
                findMs = Math.Round(findMs, 2),
                microsecondsPerLookup = Math.Round(findMs * 1000 / Lookups, 2),
                searches = Searches,
                keyword = SearchKeyword,
                matches,
                msPerSearch = Math.Round(searchMs / Searches, 3)
            };
        }

        private static List<Product> MakeLarge(List<Product> real)
        {
            List<Product> large = new List<Product>(LargeSize);
            for (int i = 0; i < LargeSize; i++)
            {
                Product p = real[i % real.Count];
                large.Add(new Product($"THW-{300000 + i}", p.Description + " (synthetic)", p.Department,
                                      p.ItemClass, p.Subclass, p.Brand, p.RegularPrice, p.Status));
            }
            return large;
        }
    }
}
