
using System;
using WebGoatCore.Models;
using Xunit;

namespace WebGoatCore.Tests.Models
{
    public class QuantityTests
    {
        // Test valid quantity values
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(50)]
        [InlineData(100)]
        public void Quantity_ShouldAcceptValidValues(int value)
        {
            var quantity = new Quantity(value);

            Assert.Equal((byte)value, quantity.Value);
        }
        //til at starte actions
        // Test negative values
        [Theory]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Quantity_ShouldRejectNegativeValues(int value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Quantity(value));
        }

        // Test values above 100
        [Theory]
        [InlineData(101)]
        [InlineData(200)]
        public void Quantity_ShouldRejectValuesAbove100(int value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Quantity(value));
        }

        // Test ToString()
        [Theory]
        [InlineData(0, "0")]
        [InlineData(50, "50")]
        [InlineData(100, "100")]
        public void Quantity_ToString_ShouldReturnValue(
            int value, string expected)
        {
            var quantity = new Quantity(value);

            Assert.Equal(expected, quantity.ToString());
        }
    }
}
