using System;

public sealed class CartQuantity
{
    public const int Maximum = 100;
    public byte Value { get; }

    public CartQuantity(int value)
    {
        if (value < 1 || value > Maximum)
            throw new ArgumentOutOfRangeException(nameof(value));

        Value = (byte)value;
    }

    public CartQuantity Add(CartQuantity other) =>
        new CartQuantity(Value + other.Value);
}