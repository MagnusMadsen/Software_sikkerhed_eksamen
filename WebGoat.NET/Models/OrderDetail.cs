using System;
using System.ComponentModel.DataAnnotations;

#pragma warning disable CS8618

namespace WebGoatCore.Models
{
    public class OrderDetail
    {
        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public double UnitPrice { get; set; }

        public virtual byte Quantity { get; set; }

        public float Discount { get; set; }

        public virtual Order Order { get; set; }

        public virtual Product Product { get; set; }

        public decimal DecimalUnitPrice =>
            Convert.ToDecimal(UnitPrice);

        public decimal ExtendedPrice =>
            DecimalUnitPrice *
            Convert.ToDecimal(1 - Discount) *
            Quantity;
    }
}