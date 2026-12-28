using System;
using System.Collections.Generic;
using Store.Core.Contracts;
using Store.Core.Models;

namespace Store.Core.Services
{
    /// <summary>
    /// Milestone M2 (Chapter 10): the first catalog, a simple list of products.
    /// Replace each <c>throw new NotImplementedException(...)</c> with your code.
    /// </summary>
    /// <remarks>
    /// Keep this version simple: store the products in a <c>List&lt;Product&gt;</c>, and have
    /// <see cref="FindById"/> and <see cref="Search"/> scan it from the front. To check for
    /// duplicate IDs in the constructor, keep a <c>HashSet&lt;string&gt;</c> of the IDs seen so
    /// far (Chapter 8): calling FindById for every new product is far too slow at
    /// 100,000 items. The /perf page times your catalog at 6,000 and 100,000 items;
    /// later milestones replace the list with faster structures behind the same interface.
    /// </remarks>
    public class ProductCatalog : IProductCatalog
    {
        /// <summary>
        /// Creates a catalog holding <paramref name="products"/> in the given order.
        /// Throws <see cref="ArgumentException"/> when two products share an item ID.
        /// </summary>
        public ProductCatalog(IEnumerable<Product> products)
        {
            throw new NotImplementedException("M2: ProductCatalog constructor");
        }

        public int Count
        {
            get { throw new NotImplementedException("M2: ProductCatalog.Count"); }
        }

        public Product? FindById(string itemId)
        {
            throw new NotImplementedException("M2: ProductCatalog.FindById");
        }

        public IReadOnlyList<Product> Search(string keyword)
        {
            throw new NotImplementedException("M2: ProductCatalog.Search");
        }
    }
}
