using System;

namespace WebGoatCore.Models
{
    public sealed class Quantity
    {
        public byte Value { get; }

        public Quantity(byte value)
        {
            if (value > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være større end 100.");
            }

            Value = value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}