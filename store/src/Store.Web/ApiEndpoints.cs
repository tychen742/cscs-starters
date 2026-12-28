using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Store.Core.Contracts;
using Store.Core.Models;
using Store.Core.Review;

namespace Store.Web
{
    /// <summary>
    /// The JSON endpoints the pages in wwwroot/ call. Each endpoint calls Store.Core and
    /// turns a NotImplementedException into "Milestone N is not built yet" (HTTP 501).
    /// </summary>
    public static class ApiEndpoints
    {
        private const int MaxResults = 50;

        public static void Map(WebApplication app, StoreData data)
        {
            app.MapGet("/api/status", () => Results.Ok(Milestones.Check()));

            app.MapGet("/api/price", (decimal unitPrice, int quantity, string? tier) => Guard("M0", () =>
            {
                string t = tier ?? "";
                decimal lineTotal = Pricing.LineTotal(unitPrice, quantity);
                decimal rate = Pricing.VolumeDiscountRate(t, lineTotal);
                decimal discount = Pricing.LineDiscount(t, lineTotal);
                decimal tax = Pricing.SalesTax(lineTotal - discount);
                decimal grandTotal = Pricing.LineGrandTotal(unitPrice, quantity, t);
                return Results.Ok(new { lineTotal, rate, discount, tax, grandTotal });
            }));

            app.MapGet("/api/report", () => Guard("M1", () =>
            {
                List<string> rejected = data.Rejected;
                return Results.Ok(new
                {
                    accepted = data.Rows.Count,
                    rejectedCount = rejected.Count,
                    rejected = rejected.GetRange(0, Math.Min(rejected.Count, 500))
                });
            }));

            app.MapGet("/api/search", (string? q) => Guard("M1", () =>
            {
                string keyword = q ?? "";
                try
                {
                    IReadOnlyList<Product> found = data.Catalog.Search(keyword);
                    List<Product> page = new List<Product>();
                    for (int i = 0; i < found.Count && i < MaxResults; i++)
                    {
                        page.Add(found[i]);
                    }
                    return Results.Ok(new { source = "M2 catalog", total = found.Count, results = page });
                }
                catch (NotImplementedException)
                {
                    // M2 is not built yet: fall back to the M1 row search.
                    List<string[]> found = CatalogLoader.SearchRows(data.Rows, keyword);
                    List<object> page = new List<object>();
                    for (int i = 0; i < found.Count && i < MaxResults; i++)
                    {
                        string[] row = found[i];
                        page.Add(new
                        {
                            itemId = row[CatalogLoader.IdField],
                            description = row[CatalogLoader.DescriptionField],
                            brand = row[CatalogLoader.BrandField],
                            regularPrice = row[CatalogLoader.PriceField]
                        });
                    }
                    return Results.Ok(new { source = "M1 rows", total = found.Count, results = page });
                }
            }));

            app.MapGet("/api/items/{id}", (string id) => Guard("M2", () =>
            {
                Product? item = data.Catalog.FindById(id);
                return item == null ? Results.NotFound(new { detail = $"No item {id}." }) : Results.Ok(item);
            }));

            app.MapGet("/api/perf", () => Guard("M2", () => Results.Ok(PerfRunner.Run(data))));
        }

        /// <summary>Runs an endpoint body and maps exceptions to HTTP results.</summary>
        private static IResult Guard(string milestone, Func<IResult> body)
        {
            try
            {
                return body();
            }
            catch (NotImplementedException ex)
            {
                // The stub's message names the milestone that is missing ("M1: ..."), which may be
                // an earlier one than this endpoint's own milestone.
                int colon = ex.Message.IndexOf(':');
                string missing = ex.Message.StartsWith("M") && colon > 1 ? ex.Message.Substring(0, colon) : milestone;
                return Results.Problem(title: $"Milestone {missing} is not built yet.",
                                       detail: ex.Message, statusCode: StatusCodes.Status501NotImplemented);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(title: "Invalid input.", detail: ex.Message,
                                       statusCode: StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                return Results.Problem(title: $"{ex.GetType().Name} in your Store.Core code.", detail: ex.Message,
                                       statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
