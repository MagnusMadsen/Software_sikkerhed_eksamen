using System;

namespace WebGoatCore.Models
{
    // Domæneprimitiv, der repræsenterer et gyldigt antal varer.
    // Klassen er sealed, hvilket forhindrer nedarvning.
    public sealed class Quantity
    {
        // Read-only property sikrer immutability.
        // Værdien kan ikke ændres, efter objektet er oprettet.
        // Byte anvendes, da det gyldige interval er inden for 0-255.
        public byte Value { get; }

        // Constructor modtager en int, så input kan valideres,
        // inden det konverteres til den mere begrænsede datatype byte.
        public Quantity(int value)
        {
            // Semantisk validering af minimumsværdien.
            // Forhindrer negative værdier og tilføjelse af 0 varer.
            if (value < 1)
            {
                // Afbryder oprettelsen af objektet ved ugyldigt input.
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være mindre end 1.");
            }

            // Semantisk validering af maksimumsværdien.
            // Håndhæver domænets forretningsregel om maksimalt 100 varer.
            if (value > 100)
            {
                // Afbryder oprettelsen af objektet ved ugyldigt input.
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være større end 100.");
            }

            // Konverterer først værdien til byte efter validering.
            // Dette sikrer, at konverteringen ikke medfører overflow.
            // Objektinvarianten er dermed opretholdt:
            // Et Quantity-objekt indeholder altid en værdi mellem 1 og 100.
            Value = (byte)value;
        }

        // Overskriver ToString-metoden, så objektets værdi
        // kan returneres som en tekststreng.
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}