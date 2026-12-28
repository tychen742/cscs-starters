using System;
using System.Collections.Generic;
using System.IO;
using Store.Core.Contracts;
using Store.Core.Models;
using Store.Core.Review;
using Store.Core.Services;

namespace Store.Web
{
    /// <summary>
    /// Loads the item file and builds the catalog with the student's Store.Core code.
    /// Anything a milestone has not built yet throws NotImplementedException, which the
    /// endpoints turn into a "not built yet" message. Nothing is cached after a failure,
    /// so the site picks up new work the next time it restarts.
    /// </summary>
    public class StoreData
    {
        private readonly object gate = new object();
        private List<string[]>? rows;
        private List<string> rejected = new List<string>();
        private IProductCatalog? catalog;

        public StoreData(string dataFile)
        {
            DataFile = dataFile;
        }

        public string DataFile { get; }

        /// <summary>The rows the M1 loader accepted, loaded once.</summary>
        public List<string[]> Rows
        {
            get
            {
                lock (gate)
                {
                    if (rows == null)
                    {
                        List<string> report = new List<string>();
                        rows = CatalogLoader.LoadRowsFromFile(DataFile, report);
                        rejected = report;
                    }
                    return rows;
                }
            }
        }

        /// <summary>The M1 loader's rejected-line report.</summary>
        public List<string> Rejected
        {
            get
            {
                _ = Rows;
                return rejected;
            }
        }

        /// <summary>The M2 catalog built from the accepted rows, built once.</summary>
        public IProductCatalog Catalog
        {
            get
            {
                lock (gate)
                {
                    if (catalog == null)
                    {
                        catalog = BuildCatalog(ToProducts(Rows));
                    }
                    return catalog;
                }
            }
        }

        public static List<Product> ToProducts(List<string[]> rows)
        {
            List<Product> products = new List<Product>(rows.Count);
            foreach (string[] row in rows)
            {
                products.Add(Product.FromRow(row));
            }
            return products;
        }

        /// <summary>
        /// The one place that chooses the catalog implementation. Later milestones
        /// change this line to try a new structure behind the same interface.
        /// </summary>
        public static IProductCatalog BuildCatalog(List<Product> products)
        {
            return new ProductCatalog(products);
        }

        /// <summary>Finds data/items.txt next to the app, or in a parent folder during development.</summary>
        public static string FindDataFile(string startFolder)
        {
            string[] starts = { AppContext.BaseDirectory, startFolder };
            foreach (string start in starts)
            {
                DirectoryInfo? folder = new DirectoryInfo(start);
                while (folder != null)
                {
                    string candidate = Path.Combine(folder.FullName, "data", "items.txt");
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                    folder = folder.Parent;
                }
            }
            throw new FileNotFoundException("Could not find data/items.txt in the app folder or its parents.");
        }
    }
}
