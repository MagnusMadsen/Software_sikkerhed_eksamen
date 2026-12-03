namespace WebGoatCore.Models
{
    public sealed class CartLine : OrderDetail
    {
        private CartQuantity _quantity;

        // Sessionen gemmer Quantity som et tal i JSON.
        public override byte Quantity
        {
            get => _quantity.Value;
            set => _quantity = new CartQuantity(value);
        }

        public void AddQuantity(Quantity quantity)
        {
            _quantity = _quantity.Add(quantity);
        }
    }
}
