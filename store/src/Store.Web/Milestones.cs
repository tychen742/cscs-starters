using System;
using System.Collections.Generic;
using Store.Core.Models;
using Store.Core.Review;
using Store.Core.Services;

namespace Store.Web
{
    /// <summary>
    /// The milestone list behind the /status page. A probe calls a little of the
    /// milestone's code: NotImplementedException means not built yet. A probe is a
    /// smoke check only; the tests decide whether the code is correct.
    /// </summary>
    public static class Milestones
    {
        private static readonly (string Id, string Chapters, string Title, Action? Probe)[] All =
        {
            ("M0", "1-6", "Pricing: line totals, Pro volume discount, sales tax", () =>
                Pricing.LineGrandTotal(10.00m, 2, "Pro")),
            ("M1", "7-9", "Item file loader, rejected-line report, keyword search", () =>
                CatalogLoader.LoadRows(new[] { "header", "THW-200001|Box|Electrical|Boxes|Boxes|Corvane|2.48|active" },
                                       new List<string>())),
            ("M2", "10", "Product class and the first catalog", () =>
                new ProductCatalog(new[] { new Product("THW-200001", "Box", "Electrical", "Boxes", "Boxes",
                                                       "Corvane", 2.48m, "active") }).FindById("THW-200001")),
            ("M3", "11", "Cart, order lines, and JSON persistence", null),
            ("M4", "12", "Fulfillment choices and stock errors at checkout", null),
            ("M5", "-", "Secured VPS and first public deployment", null),
            ("M6", "13", "Paged results and price-change events", null),
            ("M7", "14", "Your own growable array and linked list", null),
            ("M8", "15", "Cart undo, fulfillment queue, recently viewed", null),
            ("M9", "16", "Sorted listings and binary search", null),
            ("M10", "17", "Category tree and price-range filter (optional)", null),
            ("M11", "18", "Fulfillment by promised time (optional)", null),
            ("M12", "19", "Your own hash map; duplicate-order check (optional)", null),
            ("M13", "20", "Customers also bought (optional)", null),
        };

        public static List<object> Check()
        {
            List<object> results = new List<object>();
            foreach ((string id, string chapters, string title, Action? probe) in All)
            {
                string state;
                string detail = "";
                if (probe == null)
                {
                    state = "coming";
                }
                else
                {
                    try
                    {
                        probe();
                        state = "built";
                    }
                    catch (NotImplementedException ex)
                    {
                        state = "not built";
                        detail = ex.Message;
                    }
                    catch (Exception ex)
                    {
                        state = "error";
                        detail = $"{ex.GetType().Name}: {ex.Message}";
                    }
                }
                results.Add(new { id, chapters, title, state, detail });
            }
            return results;
        }
    }
}
