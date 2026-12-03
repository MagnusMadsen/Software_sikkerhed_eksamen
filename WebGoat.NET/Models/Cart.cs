using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace WebGoatCore.Models
{
    public class Cart
    {
        // Maksimalt antal varer i hele indkøbskurven.
        public const int MaxTotalQuantity = 100;

        // Indkapsler kurvens interne tilstand.
        private Dictionary<int, OrderDetail> _orderDetails =
            new Dictionary<int, OrderDetail>();

        // Sikrer, at Newtonsoft.Json anvender vores setter
        // ved deserialisering af kurven fra sessionen.
        [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
        public IDictionary<int, OrderDetail> OrderDetails
        {
            // Returnerer kopier af ordrelinjerne, så kurvens
            // interne tilstand ikke kan ændres direkte.
            get
            {
                return _orderDetails.ToDictionary(
                    item => item.Key,
                    item => CopyOrderDetail(item.Value));
            }

            // Validerer kurvens indhold ved indlæsning fra sessionen.
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                var validatedOrders = new Dictionary<int, OrderDetail>();
                int totalQuantity = 0;

                foreach (var item in value)
                {
                    var order = item.Value;

                    // Validerer hver ordrelinje gennem domæneprimitivet.
                    var quantity = new Quantity(order.Quantity);

                    totalQuantity += quantity.Value;

                    // Sikrer, at kurvens samlede antal ikke overstiger 100.
                    if (totalQuantity > MaxTotalQuantity)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(value),
                            "Kurven må maksimalt indeholde 100 varer.");
                    }

                    validatedOrders.Add(
                        item.Key,
                        CopyOrderDetail(order));
                }

                // Opdaterer først kurven efter gennemført validering.
                _orderDetails = validatedOrders;
            }
        }

        // Beregner kurvens samlede pris.
        public decimal SubTotal =>
            _orderDetails.Values.Sum(od => od.ExtendedPrice);

        // Beregner det samlede antal varer i kurven.
        public int TotalQuantity =>
            _orderDetails.Values.Sum(od => (int)od.Quantity);

        // Tilføjer varer og håndhæver kurvens forretningsregler.
        public bool AddOrder(OrderDetail orderDetail)
        {
            // Validerer antallet gennem domæneprimitivet.
            var quantity = new Quantity(orderDetail.Quantity);

            // Afviser tilføjelsen, hvis kurvens maksimum overskrides.
            if (TotalQuantity + quantity.Value > MaxTotalQuantity)
            {
                return false;
            }

            // Kontrollerer, om produktet allerede findes i kurven.
            if (_orderDetails.ContainsKey(orderDetail.ProductId))
            {
                var originalOrder =
                    _orderDetails[orderDetail.ProductId];

                // Validerer det nye samlede antal af produktet.
                var newQuantity = new Quantity(
                    originalOrder.Quantity + quantity.Value);

                // Opdaterer først antallet efter validering.
                originalOrder.Quantity = newQuantity.Value;
            }
            else
            {
                // Tilføjer en kopi af ordrelinjen for at beskytte
                // kurvens interne tilstand mod direkte ændringer.
                _orderDetails.Add(
                    orderDetail.ProductId,
                    CopyOrderDetail(orderDetail));
            }

            return true;
        }

        // Fjerner en ordrelinje fra indkøbskurven.
        public bool RemoveOrder(int productId)
        {
            return _orderDetails.Remove(productId);
        }

        // Kopierer ordrelinjen for at beskytte dens interne værdier.
        private static OrderDetail CopyOrderDetail(OrderDetail order)
        {
            return new OrderDetail
            {
                OrderId = order.OrderId,
                ProductId = order.ProductId,
                UnitPrice = order.UnitPrice,
                Quantity = order.Quantity,
                Discount = order.Discount,
                Order = order.Order,
                Product = order.Product
            };
        }
    }
}