
// Giver adgang til ArgumentOutOfRangeException fra .NET.
using System;
// Giver adgang til Quantity, som er klassen, vi tester.
using WebGoatCore.Models;
// Giver adgang til xUnits testværktøjer som Theory, InlineData og Assert.
using Xunit;

// Navnerummet placerer klassen blandt modeltestene.
namespace WebGoatCore.Tests.Models
{
    // Samler testmetoderne for Quantity i én klasse.
    public class QuantityTests
    {
        // Test valid quantity values
        // xUnit kører testen én gang for hver række med InlineData.
        [Theory]
        // 0 er den laveste tilladte værdi.
        [InlineData(0)]
        // Tester tallet lige over minimum.
        [InlineData(1)]
        // 50 ligger midt i det tilladte interval.
        [InlineData(50)]
        // 100 er den højeste tilladte værdi.
        [InlineData(100)]
        // value får tallet fra InlineData. void betyder, at metoden kører uden returværdi.
        public void Quantity_ShouldAcceptValidValues(int value)
        {
            // new kalder konstruktøren, som validerer tallet.
            // Med var udleder C# typen Quantity fra det, der står efter =.
            var quantity = new Quantity(value);

            // Assert.Equal får den forventede værdi først og quantity.Value bagefter.
            // (byte) konverterer value til samme type som quantity.Value.
            Assert.Equal((byte)value, quantity.Value);
        }
        //til at starte actions
        // Test negative values
        // Samme test køres for begge negative tal.
        [Theory]
        // -1 ligger lige under minimum på 0.
        [InlineData(-1)]
        // Tester også et tal længere under minimum.
        [InlineData(-100)]
        // xUnit sender det negative tal ind gennem parameteren value.
        public void Quantity_ShouldRejectNegativeValues(int value)
        {
            // Assert.Throws kræver, at konstruktøren kaster ArgumentOutOfRangeException.
            Assert.Throws<ArgumentOutOfRangeException>(
                // Lambdaen () => udsætter oprettelsen, til xUnit kalder funktionen.
                () => new Quantity(value));
        }

        // Test values above 100
        // Køres én gang for hvert tal over maksimum i testdataene.
        [Theory]
        // 101 er det første heltal over grænsen på 100.
        [InlineData(101)]
        // Tester også et tal længere over grænsen.
        [InlineData(200)]
        // value er den værdi over 100, som metoden skal prøve med.
        public void Quantity_ShouldRejectValuesAbove100(int value)
        {
            // Tal over den øvre grænse skal give samme undtagelse som negative tal.
            Assert.Throws<ArgumentOutOfRangeException>(
                // xUnit kalder funktionen og kan fange undtagelsen fra konstruktøren.
                () => new Quantity(value));
        }

        // Test ToString()
        // Kører testen én gang for hvert par af tal og forventet tekst.
        [Theory]
        // Tjekker tekstresultatet for den laveste tilladte værdi.
        [InlineData(0, "0")]
        // Tjekker en værdi mellem de to grænser.
        [InlineData(50, "50")]
        // Tjekker tekstresultatet for den højeste tilladte værdi.
        [InlineData(100, "100")]
        // value er tallet, og expected er den forventede tekst fra samme række.
        public void Quantity_ToString_ShouldReturnValue(
            int value, string expected)
        {
            // Opretter en Quantity med det tal, vi vil have som tekst.
            var quantity = new Quantity(value);

            // Sammenligner den forventede tekst med det, som ToString() returnerer.
            Assert.Equal(expected, quantity.ToString());
        }
    }
}
