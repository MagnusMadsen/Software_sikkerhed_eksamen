using System;

namespace WebGoatCore.Models
{
    public readonly struct CartQuantity
    {
        public const int Maximum = 100;

        public byte Value { get; }

        public CartQuantity(int value)
        {
            if (value < 0 || value > Maximum)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    $"Mængden pr. vare i kurven skal være mellem 0 og {Maximum}.");
            }

            Value = (byte)value;
        }

        public CartQuantity Add(Quantity quantity)
        {
            return new CartQuantity(Value + quantity.Value);
        }
    }
}
