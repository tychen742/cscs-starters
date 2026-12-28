using System;
using System.Collections.Generic;
using Store.Core.Models;
using Store.Core.Services;
using Xunit;

namespace Store.Core.Tests
{
    /// <summary>
    /// Visible tests for M2. Run them with: dotnet test --filter Milestone=M2
    /// </summary>
    [Trait("Milestone", "M2")]
    public class ProductTests
    {
        private static Product Box(string id = "THW-200001", string status = "active")
        {
            return new Product(id, "Corvane Metal Box, 1-gang", "Electrical", "Boxes and Conduit",
                               "Boxes", "Corvane", 2.48m, status);
        }

        [Fact]
        public void Constructor_StoresTrimmedValues()
        {
            Product p = new Product("THW-200007", "  Lumora Duplex Outlet  ", " Electrical ", " Wiring Devices ",
                                    " Outlets ", " Lumora ", 1.28m, "active");

            Assert.Equal("THW-200007", p.ItemId);
            Assert.Equal("Lumora Duplex Outlet", p.Description);
            Assert.Equal("Electrical", p.Department);
            Assert.Equal("Wiring Devices", p.ItemClass);
            Assert.Equal("Outlets", p.Subclass);
            Assert.Equal("Lumora", p.Brand);
            Assert.Equal(1.28m, p.RegularPrice);
            Assert.Equal("active", p.Status);
        }

        [Fact]
        public void Constructor_AllowsBlankClassAndSubclass()
        {
            Product p = new Product("THW-200008", "Gift card", "Services", "", " ", "Thistlewood", 25.00m, "active");
            Assert.Equal("", p.ItemClass);
            Assert.Equal("", p.Subclass);
        }

        [Theory]
        [InlineData("THW200001", "Box", "Electrical", "Corvane", 2.48, "active")]
        [InlineData("THW-200001", " ", "Electrical", "Corvane", 2.48, "active")]
        [InlineData("THW-200001", "Box", "", "Corvane", 2.48, "active")]
        [InlineData("THW-200001", "Box", "Electrical", "", 2.48, "active")]
        [InlineData("THW-200001", "Box", "Electrical", "Corvane", 0.00, "active")]
        [InlineData("THW-200001", "Box", "Electrical", "Corvane", -2.48, "active")]
        [InlineData("THW-200001", "Box", "Electrical", "Corvane", 2.48, "sold out")]
        public void Constructor_RejectsInvalidValues(string id, string description, string department,
                                                     string brand, decimal price, string status)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Product(id, description, department, "Boxes and Conduit", "Boxes", brand, price, status));
        }

        [Theory]
        [InlineData("active", true)]
        [InlineData("seasonal", true)]
        [InlineData("clearance", true)]
        [InlineData("discontinued", false)]
        public void IsAvailable_FalseOnlyWhenDiscontinued(string status, bool expected)
        {
            Assert.Equal(expected, Box(status: status).IsAvailable);
        }

        [Fact]
        public void FromRow_ConvertsTheLoaderRow()
        {
            string[] row = { "THW-200001", "Corvane Metal Box, 1-gang", "Electrical", "Boxes and Conduit",
                             "Boxes", "Corvane", "2.48", "active" };
            Product p = Product.FromRow(row);
            Assert.Equal("THW-200001", p.ItemId);
            Assert.Equal(2.48m, p.RegularPrice);
        }

        // Add your own M2 Product tests below.
    }

    [Trait("Milestone", "M2")]
    public class ProductCatalogTests
    {
        private static List<Product> Sample()
        {
            return new List<Product>
            {
                new Product("THW-200001", "Corvane Metal Box, 1-gang", "Electrical", "Boxes", "Boxes", "Corvane", 2.48m, "active"),
                new Product("THW-200005", "Lumora 15A GFCI Outlet", "Electrical", "Wiring Devices", "Outlets", "Lumora", 18.98m, "active"),
                new Product("THW-200006", "Lumora 20A GFCI Outlet", "Electrical", "Wiring Devices", "Outlets", "Lumora", 21.98m, "active"),
                new Product("THW-400010", "Brightfield Interior Paint, gallon", "Paint", "Interior", "Wall Paint", "Brightfield", 34.98m, "seasonal"),
            };
        }

        [Fact]
        public void Count_IsTheNumberOfProducts()
        {
            Assert.Equal(4, new ProductCatalog(Sample()).Count);
            Assert.Equal(0, new ProductCatalog(new List<Product>()).Count);
        }

        [Fact]
        public void Constructor_RejectsDuplicateIds()
        {
            List<Product> products = Sample();
            products.Add(new Product("THW-200005", "Another outlet", "Electrical", "", "", "Lumora", 1.00m, "active"));
            Assert.ThrowsAny<ArgumentException>(() => new ProductCatalog(products));
        }

        [Fact]
        public void FindById_ReturnsTheProductOrNull()
        {
            ProductCatalog catalog = new ProductCatalog(Sample());

            Product? found = catalog.FindById("THW-200006");
            Assert.NotNull(found);
            Assert.Equal("Lumora 20A GFCI Outlet", found!.Description);
            Assert.Null(catalog.FindById("THW-999999"));
        }

        [Fact]
        public void Search_ReturnsMatchesInCatalogOrder()
        {
            ProductCatalog catalog = new ProductCatalog(Sample());

            IReadOnlyList<Product> found = catalog.Search("gfci");
            Assert.Equal(2, found.Count);
            Assert.Equal("THW-200005", found[0].ItemId);
            Assert.Equal("THW-200006", found[1].ItemId);
        }

        [Theory]
        [InlineData("LUMORA", 2)]
        [InlineData("paint", 1)]
        [InlineData("", 0)]
        [InlineData("ladder", 0)]
        public void Search_MatchesDescriptionOrBrandIgnoringCase(string keyword, int expected)
        {
            Assert.Equal(expected, new ProductCatalog(Sample()).Search(keyword).Count);
        }

        // Add your own M2 catalog tests below.
    }
}
