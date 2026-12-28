using System;

namespace Store.Core.Models
{
    /// <summary>
    /// Milestone M2 (Chapter 10): one item the store sells.
    /// Replace each <c>throw new NotImplementedException(...)</c> with your code.
    /// Keep the constructor and property signatures: the web shell and the tests use them.
    /// </summary>
    /// <remarks>
    /// A Product is always valid: the constructor checks every value and throws
    /// <see cref="ArgumentException"/> (with a message naming the problem) instead of
    /// creating a bad object. Properties have no public setters.
    /// </remarks>
    public class Product
    {
        /// <summary>The statuses an item can have.</summary>
        public static readonly string[] Statuses = { "active", "seasonal", "clearance", "discontinued" };

        /// <summary>
        /// Creates a product. Rules:
        /// <list type="bullet">
        /// <item>item ID: "THW-" and six digits (you may call <c>CatalogLoader.IsValidItemId</c>)</item>
        /// <item>description, department, and brand: not blank; store them trimmed</item>
        /// <item>class and subclass: may be blank; store them trimmed</item>
        /// <item>price: greater than 0</item>
        /// <item>status: one of <see cref="Statuses"/></item>
        /// </list>
        /// </summary>
        public Product(string itemId, string description, string department, string itemClass,
                       string subclass, string brand, decimal regularPrice, string status)
        {
            throw new NotImplementedException("M2: Product constructor");
        }

        public string ItemId { get; }
        public string Description { get; }
        public string Department { get; }
        public string ItemClass { get; }
        public string Subclass { get; }
        public string Brand { get; }
        public decimal RegularPrice { get; }
        public string Status { get; }

        /// <summary>True unless the status is "discontinued".</summary>
        public bool IsAvailable
        {
            get { throw new NotImplementedException("M2: Product.IsAvailable"); }
        }

        /// <summary>
        /// Creates a product from one row returned by <c>CatalogLoader.LoadRows</c>.
        /// The price field is text; convert it with <c>CultureInfo.InvariantCulture</c>.
        /// </summary>
        public static Product FromRow(string[] fields)
        {
            throw new NotImplementedException("M2: Product.FromRow");
        }

        public override string ToString()
        {
            return $"{ItemId} {Description} ${RegularPrice:F2}";
        }
    }
}
