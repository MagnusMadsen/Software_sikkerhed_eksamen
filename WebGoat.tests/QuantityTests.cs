
using System;  // Giver adgang til ArgumentOutOfRangeException.
using WebGoatCore.Models;  // Giver adgang til Quantity.
using Xunit;  // Giver adgang til Theory, InlineData og Assert.

namespace WebGoatCore.Tests.Models  // Navnerum til modeltestene.
{
    public class QuantityTests  // Samler testene for Quantity.
    {
        // Test valid quantity values
        [Theory]  // xUnit kører testen én gang for hver række med InlineData.
        [InlineData(0)]  // Laveste tilladte værdi.
        [InlineData(1)]  // Tallet lige over minimum.
        [InlineData(50)]  // Midt i det tilladte interval.
        [InlineData(100)]  // Højeste tilladte værdi.
        public void Quantity_ShouldAcceptValidValues(int value)  // value får tallet. void angiver ingen returværdi.
        {
            var quantity = new Quantity(value);  // Konstruktøren tjekker tallet. C# udleder typen ved var.

            Assert.Equal((byte)value, quantity.Value);  // Sammenligner det forventede tal som byte med den gemte værdi.
        }
        // til at starte actions
        // Test negative values
        [Theory]  // Kører samme test for begge negative tal.
        [InlineData(-1)]  // Tallet lige under den nedre grænse på 0.
        [InlineData(-100)]  // Et tal længere under grænsen.
        public void Quantity_ShouldRejectNegativeValues(int value)  // value er det negative tal fra InlineData.
        {
            Assert.Throws<ArgumentOutOfRangeException>(  // Kræver, at konstruktøren kaster den angivne undtagelse.
                () => new Quantity(value));  // Lambdaen udsætter oprettelsen, til xUnit kalder funktionen.
        }

        // Test values above 100
        [Theory]  // Kører én gang for hvert tal over maksimum i testdataene.
        [InlineData(101)]  // Det første heltal over grænsen på 100.
        [InlineData(200)]  // Et tal længere over grænsen.
        public void Quantity_ShouldRejectValuesAbove100(int value)  // value er tallet over 100 fra InlineData.
        {
            Assert.Throws<ArgumentOutOfRangeException>(  // Forventer samme undtagelse som ved negative tal.
                () => new Quantity(value));  // xUnit kalder funktionen og kan fange undtagelsen.
        }

        // Test ToString()
        [Theory]  // Kører én gang for hvert par af tal og forventet tekst.
        [InlineData(0, "0")]  // Tjekker den nedre grænse som tekst.
        [InlineData(50, "50")]  // Tjekker et tal mellem de to grænser.
        [InlineData(100, "100")]  // Tjekker den øvre grænse som tekst.
        public void Quantity_ToString_ShouldReturnValue(
            int value, string expected)  // value er tallet, og expected er den forventede tekst.
        {
            var quantity = new Quantity(value);  // Opretter en Quantity med tallet, vi vil have som tekst.

            Assert.Equal(expected, quantity.ToString());  // Sammenligner den forventede tekst med resultatet.
        }
    }
}
