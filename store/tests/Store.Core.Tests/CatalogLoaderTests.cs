using System.Collections.Generic;
using System.IO;
using Store.Core.Review;
using Xunit;

namespace Store.Core.Tests
{
    /// <summary>
    /// Visible tests for M1. Run them with: dotnet test --filter Milestone=M1
    /// </summary>
    [Trait("Milestone", "M1")]
    public class CatalogLoaderTests
    {
        private const string Header = "item_id|description|department|class|subclass|brand|regular_price|status";

        private static readonly string[] Sample =
        {
            Header,
            "THW-200001|Corvane Metal Box, 1-gang|Electrical|Boxes and Conduit|Boxes|Corvane|2.48|active",
            "THW-200002|Corvane Metal Box, 2-gang|Electrical|Boxes and Conduit|Boxes|Corvane|4.98",
            "THW200003|Corvane Metal Box, 3-gang|Electrical|Boxes and Conduit|Boxes|Corvane|7.48|active",
            "",
            "THW-200004|   |Electrical|Boxes and Conduit|Boxes|Corvane|1.98|active",
            "THW-200005|Lumora 15A GFCI Outlet|Electrical|Wiring Devices|Outlets|Lumora|1O.98|active",
            "THW-200006|Lumora 20A GFCI Outlet|Electrical|Wiring Devices|Outlets|Lumora|-21.98|active",
            "  THW-200007 | Lumora Duplex Outlet, white | Electrical | Wiring Devices | Outlets | Lumora | 1.28 | active ",
            "THW-200001|Corvane Metal Box, duplicate|Electrical|Boxes and Conduit|Boxes|Corvane|9.99|active",
        };

        [Theory]
        [InlineData("THW-200001", true)]
        [InlineData("THW-999999", true)]
        [InlineData("THW200001", false)]
        [InlineData("THW-20001", false)]
        [InlineData("THW-2000011", false)]
        [InlineData("THW-20000A", false)]
        [InlineData("thw-200001", false)]
        [InlineData("", false)]
        public void IsValidItemId_ChecksFormat(string id, bool expected)
        {
            Assert.Equal(expected, CatalogLoader.IsValidItemId(id));
        }

        [Fact]
        public void LoadRows_KeepsValidRowsInOrder()
        {
            List<string[]> rows = CatalogLoader.LoadRows(Sample, new List<string>());

            Assert.Equal(3, rows.Count);
            Assert.Equal("THW-200001", rows[0][CatalogLoader.IdField]);
            Assert.Equal("THW-200007", rows[1][CatalogLoader.IdField]);
            Assert.Equal("THW-200001", rows[2][CatalogLoader.IdField]);
        }

        [Fact]
        public void LoadRows_TrimsFields()
        {
            List<string[]> rows = CatalogLoader.LoadRows(Sample, new List<string>());

            Assert.Equal("Lumora Duplex Outlet, white", rows[1][CatalogLoader.DescriptionField]);
            Assert.Equal("1.28", rows[1][CatalogLoader.PriceField]);
        }

        [Fact]
        public void LoadRows_ReportsEachBadLineWithItsNumberAndReason()
        {
            List<string> rejected = new List<string>();
            CatalogLoader.LoadRows(Sample, rejected);

            Assert.Equal(new List<string>
            {
                "line 3: wrong number of fields",
                "line 4: bad item ID",
                "line 6: empty description",
                "line 7: price not a number",
                "line 8: price not positive",
            }, rejected);
        }

        [Fact]
        public void LoadRows_HeaderOnlyGivesNoRows()
        {
            List<string> rejected = new List<string>();
            Assert.Empty(CatalogLoader.LoadRows(new[] { Header }, rejected));
            Assert.Empty(rejected);
        }

        [Fact]
        public void LoadRowsFromFile_ReadsTheFile()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, Sample);
                List<string> rejected = new List<string>();
                List<string[]> rows = CatalogLoader.LoadRowsFromFile(path, rejected);
                Assert.Equal(3, rows.Count);
                Assert.Equal(5, rejected.Count);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void BuildPriceIndex_KeepsFirstPriceForADuplicateId()
        {
            List<string[]> rows = CatalogLoader.LoadRows(Sample, new List<string>());
            Dictionary<string, decimal> prices = CatalogLoader.BuildPriceIndex(rows);

            Assert.Equal(2, prices.Count);
            Assert.Equal(2.48m, prices["THW-200001"]);
            Assert.Equal(1.28m, prices["THW-200007"]);
        }

        [Theory]
        [InlineData("outlet", 1)]
        [InlineData("CORVANE", 2)]
        [InlineData("box", 2)]
        [InlineData("   ", 0)]
        [InlineData("ladder", 0)]
        public void SearchRows_MatchesDescriptionOrBrandIgnoringCase(string keyword, int expected)
        {
            List<string[]> rows = CatalogLoader.LoadRows(Sample, new List<string>());
            Assert.Equal(expected, CatalogLoader.SearchRows(rows, keyword).Count);
        }

        // Add your own M1 tests below.
    }
}
