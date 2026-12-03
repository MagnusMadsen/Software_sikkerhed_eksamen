using System.Collections.Generic;
using System.Linq;

namespace WebGoatCore.Models
{
    public class Cart
    {
        // NYT: Maksimalt antal varer i hele indkøbskurven.
        public const int MaxTotalQuantity = 250;

        //public List<OrderDetail> OrderDetails { get; set; }
        public IDictionary<int, OrderDetail> OrderDetails { get; set; }

        // NYT: Beregner det samlede antal varer på tværs
        // af alle ordrelinjer i indkøbskurven.
        public int TotalQuantity =>
            OrderDetails.Values.Sum(od => (int)od.Quantity);

        public decimal SubTotal =>
            OrderDetails.Values.Sum(od => od.ExtendedPrice);

        public Cart()
        {
            OrderDetails = new Dictionary<int, OrderDetail>();
        }
    }
}