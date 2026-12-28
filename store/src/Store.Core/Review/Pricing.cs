using System;

namespace Store.Core.Review
{
    /// <summary>
    /// Milestone M0 (Chapters 1-6): order-line pricing for the Thistlewood online store.
    /// Replace each <c>throw new NotImplementedException(...)</c> with your code.
    /// Do not change the method names, parameters, or return types: the web shell calls them.
    /// </summary>
    /// <remarks>
    /// Thistlewood rules (the same rules as Chapter 3):
    /// <list type="bullet">
    /// <item>A line total is unit price times quantity.</item>
    /// <item>Only Pro members get a volume discount, one rate for the whole line by its total:
    /// under $250 0%; under $1,000 3%; under $5,000 5%; $5,000 or more 8%.</item>
    /// <item>Basic and Plus members, and guests (an empty tier, ""), get no volume discount.</item>
    /// <item>Sales tax is 6% of the discounted amount, rounded to cents with <c>Math.Round(amount, 2)</c>.</item>
    /// </list>
    /// </remarks>
    public static class Pricing
    {
        public const decimal SalesTaxRate = 0.06m;
        public const int MaxQuantity = 999;

        /// <summary>
        /// Returns <paramref name="unitPrice"/> times <paramref name="quantity"/>.
        /// Throws <see cref="ArgumentOutOfRangeException"/> when the price is zero or negative,
        /// or the quantity is outside 1 to <see cref="MaxQuantity"/>.
        /// </summary>
        public static decimal LineTotal(decimal unitPrice, int quantity)
        {
            throw new NotImplementedException("M0: Pricing.LineTotal");
        }

        /// <summary>
        /// Returns the volume discount rate for a line, such as 0.03m for 3%.
        /// <paramref name="tier"/> is "Basic", "Plus", "Pro", or "" for a guest (exact spelling).
        /// Throws <see cref="ArgumentException"/> for any other tier, and
        /// <see cref="ArgumentOutOfRangeException"/> when the line total is negative.
        /// </summary>
        public static decimal VolumeDiscountRate(string tier, decimal lineTotal)
        {
            throw new NotImplementedException("M0: Pricing.VolumeDiscountRate");
        }

        /// <summary>
        /// Returns the discount in dollars: the line total times the volume rate, rounded to cents with <c>Math.Round(amount, 2)</c>.
        /// </summary>
        public static decimal LineDiscount(string tier, decimal lineTotal)
        {
            throw new NotImplementedException("M0: Pricing.LineDiscount");
        }

        /// <summary>
        /// Returns 6% of <paramref name="taxableAmount"/>, rounded to cents.
        /// Throws <see cref="ArgumentOutOfRangeException"/> when the amount is negative.
        /// </summary>
        public static decimal SalesTax(decimal taxableAmount)
        {
            throw new NotImplementedException("M0: Pricing.SalesTax");
        }

        /// <summary>
        /// Returns what the customer pays for one line: line total, minus the discount,
        /// plus sales tax on the discounted amount. Use your other methods.
        /// </summary>
        public static decimal LineGrandTotal(decimal unitPrice, int quantity, string tier)
        {
            throw new NotImplementedException("M0: Pricing.LineGrandTotal");
        }
    }
}
