using System.Collections.Generic;
using Store.Core.Models;

namespace Store.Core.Contracts
{
    /// <summary>
    /// The catalog the web shell uses for product pages, search, and the /perf page.
    /// Frozen: do not change this file. Later milestones give you new ways to implement
    /// it; the shell keeps calling the same three members.
    /// </summary>
    public interface IProductCatalog
    {
        /// <summary>The number of products in the catalog.</summary>
        int Count { get; }

        /// <summary>Returns the product with this item ID, or null when there is none.</summary>
        Product? FindById(string itemId);

        /// <summary>
        /// Returns the products whose description or brand contains the keyword, ignoring case,
        /// in catalog order. A blank keyword returns an empty list.
        /// </summary>
        IReadOnlyList<Product> Search(string keyword);
    }
}
