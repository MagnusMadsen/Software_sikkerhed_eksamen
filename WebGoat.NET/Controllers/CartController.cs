using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        // Repository til at hente produktinformation.
        private readonly ProductRepository _productRepository;

        public CartController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Henter brugerens indkøbskurv fra sessionen.
        private Cart GetCart()
        {
            HttpContext.Session.TryGet<Cart>("Cart", out var cart);

            if (cart == null)
            {
                cart = new Cart();
            }

            return cart;
        }

        // Viser brugerens indkøbskurv.
        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost("{productId}")]
        public IActionResult AddOrder(int productId, int quantity)
        {
            // Syntaktisk validering gennem model binding.
            if (!ModelState.IsValid)
            {
                return BadRequest("Ugyldigt input.");
            }

            try
            {
                // Semantisk validering gennem domæneprimitivet.
                var validatedQuantity = new Quantity(quantity);

                // Henter produktinformation.
                var product = _productRepository.GetProductById(productId);

                // Henter brugerens indkøbskurv.
                var cart = GetCart();

                // Opretter en ordrelinje med valideret quantity.
                var orderDetail = new OrderDetail()
                {
                    Discount = 0.0F,
                    ProductId = productId,
                    Quantity = validatedQuantity.Value,
                    Product = product,
                    UnitPrice = product.UnitPrice
                };

                // Overlader validering og tilføjelse til Cart-klassen.
                if (!cart.AddOrder(orderDetail))
                {
                    return BadRequest(
                        "Kurven må maksimalt indeholde 100 varer.");
                }

                // Gemmer først kurven efter gennemført validering.
                HttpContext.Session.Set("Cart", cart);

                return RedirectToAction("Index");
            }
            catch (ArgumentOutOfRangeException)
            {
                // Kontrolleret fejlhåndtering ved ugyldige værdier.
                return BadRequest("Quantity skal være mellem 1 og 100.");
            }
        }

        [HttpGet("{productId}")]
        public IActionResult RemoveOrder(int productId)
        {
            try
            {
                // Henter brugerens indkøbskurv.
                var cart = GetCart();

                // Overlader fjernelse af produktet til Cart-klassen.
                if (!cart.RemoveOrder(productId))
                {
                    return View(
                        "RemoveOrderError",
                        string.Format(
                            "Product {0} was not found in your cart.",
                            productId));
                }

                // Gemmer den opdaterede kurv.
                HttpContext.Session.Set("Cart", cart);

                Response.Redirect("~/ViewCart.aspx");
            }
            catch (Exception ex)
            {
                return View(
                    "RemoveOrderError",
                    string.Format(
                        "An error has occurred: {0}",
                        ex.Message));
            }

            return RedirectToAction("Index");
        }
    }
}