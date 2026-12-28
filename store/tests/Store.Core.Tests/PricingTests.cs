using System;
using Store.Core.Review;
using Xunit;

namespace Store.Core.Tests
{
    /// <summary>
    /// Visible tests for M0. Run them with: dotnet test --filter Milestone=M0
    /// Grading also runs hidden tests, so add your own cases at the bottom.
    /// </summary>
    [Trait("Milestone", "M0")]
    public class PricingTests
    {
        [Theory]
        [InlineData(2.48, 1, 2.48)]
        [InlineData(24.98, 12, 299.76)]
        [InlineData(0.01, 999, 9.99)]
        public void LineTotal_MultipliesPriceByQuantity(decimal price, int quantity, decimal expected)
        {
            Assert.Equal(expected, Pricing.LineTotal(price, quantity));
        }

        [Theory]
        [InlineData(0.00, 1)]
        [InlineData(-1.00, 1)]
        [InlineData(5.00, 0)]
        [InlineData(5.00, 1000)]
        public void LineTotal_RejectsBadInput(decimal price, int quantity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Pricing.LineTotal(price, quantity));
        }

        [Theory]
        [InlineData(0.00, 0.00)]
        [InlineData(249.99, 0.00)]
        [InlineData(250.00, 0.03)]
        [InlineData(999.99, 0.03)]
        [InlineData(1000.00, 0.05)]
        [InlineData(4999.99, 0.05)]
        [InlineData(5000.00, 0.08)]
        public void VolumeDiscountRate_ProBands(decimal lineTotal, decimal expected)
        {
            Assert.Equal(expected, Pricing.VolumeDiscountRate("Pro", lineTotal));
        }

        [Theory]
        [InlineData("")]
        [InlineData("Basic")]
        [InlineData("Plus")]
        public void VolumeDiscountRate_OtherTiersGetNone(string tier)
        {
            Assert.Equal(0.00m, Pricing.VolumeDiscountRate(tier, 6000.00m));
        }

        [Theory]
        [InlineData("Gold")]
        [InlineData("pro")]
        public void VolumeDiscountRate_RejectsUnknownTier(string tier)
        {
            Assert.Throws<ArgumentException>(() => Pricing.VolumeDiscountRate(tier, 100.00m));
        }

        [Fact]
        public void VolumeDiscountRate_RejectsNegativeTotal()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Pricing.VolumeDiscountRate("Pro", -0.01m));
        }

        [Theory]
        [InlineData("Pro", 299.76, 8.99)]
        [InlineData("Pro", 1234.40, 61.72)]
        [InlineData("Plus", 1234.40, 0.00)]
        public void LineDiscount_RoundsToCents(string tier, decimal lineTotal, decimal expected)
        {
            Assert.Equal(expected, Pricing.LineDiscount(tier, lineTotal));
        }

        [Theory]
        [InlineData(100.00, 6.00)]
        [InlineData(290.77, 17.45)]
        [InlineData(0.00, 0.00)]
        public void SalesTax_SixPercentRoundedToCents(decimal taxable, decimal expected)
        {
            Assert.Equal(expected, Pricing.SalesTax(taxable));
        }

        [Fact]
        public void SalesTax_RejectsNegativeAmount()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Pricing.SalesTax(-1.00m));
        }

        [Theory]
        [InlineData(24.98, 12, "Pro", 308.22)]   // 299.76 - 8.99 = 290.77, + 17.45 tax
        [InlineData(24.98, 12, "", 317.75)]      // 299.76 + 17.99 tax
        public void LineGrandTotal_CombinesTheSteps(decimal price, int quantity, string tier, decimal expected)
        {
            Assert.Equal(expected, Pricing.LineGrandTotal(price, quantity, tier));
        }

        // Add your own M0 tests below.
    }
}
