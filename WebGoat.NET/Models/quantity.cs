using System;

namespace WebGoatCore.Models
{
    public sealed class Quantity
    {
        public byte Value { get; }

        public Quantity(int value)
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være mindre end 1.");
            }

            if (value > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være større end 100.");
            }

            Value = (byte)value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}

