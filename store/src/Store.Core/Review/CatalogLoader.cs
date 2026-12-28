using System;
using System.Collections.Generic;

namespace Store.Core.Review
{
    /// <summary>
    /// Milestone M1 (Chapters 7-9): load the Thistlewood item file and search it.
    /// Replace each <c>throw new NotImplementedException(...)</c> with your code.
    /// Do not change the method names, parameters, or return types: the web shell calls them.
    /// </summary>
    /// <remarks>
    /// <para>The item file, <c>data/items.txt</c>, is pipe-delimited (<c>|</c>), because item
    /// descriptions contain commas. Line 1 is a header. Every other line has eight fields,
    /// in the order of the index constants below. Example:</para>
    /// <code>THW-200001|Corvane Metal Box, 1-gang|Electrical|Boxes and Conduit|Boxes|Corvane|2.48|active</code>
    /// <para>About 1 line in 97 has a planted problem. Your loader keeps the good rows and
    /// reports the bad ones; it never stops on a bad line.</para>
    /// </remarks>
    public static class CatalogLoader
    {
        public const int FieldCount = 8;
        public const int IdField = 0;
        public const int DescriptionField = 1;
        public const int DepartmentField = 2;
        public const int ClassField = 3;
        public const int SubclassField = 4;
        public const int BrandField = 5;
        public const int PriceField = 6;
        public const int StatusField = 7;

        /// <summary>
        /// Returns true when <paramref name="itemId"/> is "THW-" followed by exactly six digits,
        /// such as "THW-200001".
        /// </summary>
        public static bool IsValidItemId(string itemId)
        {
            throw new NotImplementedException("M1: CatalogLoader.IsValidItemId");
        }

        /// <summary>
        /// Splits each line after the header into trimmed fields and returns the valid rows, in file order.
        /// Skips blank lines without reporting them. For each invalid line, adds one entry to
        /// <paramref name="rejected"/> in the form <c>"line N: reason"</c>, where N is the line's
        /// number in the file (the header is line 1). Check the rules in this order and report the first that fails:
        /// <list type="number">
        /// <item>not exactly <see cref="FieldCount"/> fields: "wrong number of fields"</item>
        /// <item>item ID fails <see cref="IsValidItemId"/>: "bad item ID"</item>
        /// <item>description empty after trimming: "empty description"</item>
        /// <item>price does not parse as a decimal (use <c>CultureInfo.InvariantCulture</c>): "price not a number"</item>
        /// <item>price zero or negative: "price not positive"</item>
        /// </list>
        /// </summary>
        public static List<string[]> LoadRows(string[] lines, List<string> rejected)
        {
            throw new NotImplementedException("M1: CatalogLoader.LoadRows");
        }

        /// <summary>
        /// Reads every line of the file at <paramref name="path"/> and passes them to <see cref="LoadRows"/>.
        /// </summary>
        public static List<string[]> LoadRowsFromFile(string path, List<string> rejected)
        {
            throw new NotImplementedException("M1: CatalogLoader.LoadRowsFromFile");
        }

        /// <summary>
        /// Returns a dictionary from item ID to price for the given rows.
        /// When two rows share an item ID, keep the first.
        /// </summary>
        public static Dictionary<string, decimal> BuildPriceIndex(List<string[]> rows)
        {
            throw new NotImplementedException("M1: CatalogLoader.BuildPriceIndex");
        }

        /// <summary>
        /// Returns the rows whose description or brand contains <paramref name="keyword"/>,
        /// ignoring case, in their original order. A blank keyword returns an empty list.
        /// </summary>
        public static List<string[]> SearchRows(List<string[]> rows, string keyword)
        {
            throw new NotImplementedException("M1: CatalogLoader.SearchRows");
        }
    }
}
