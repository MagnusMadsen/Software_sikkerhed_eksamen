using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        private readonly ProductRepository _productRepository;

        public CartController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        private Cart GetCart()
        {
            HttpContext.Session.TryGet<Cart>("Cart", out var cart);

            if (cart == null)
            {
                cart = new Cart();
            }

            return cart;
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

       [HttpPost("{productId}")]

        public IActionResult AddOrder(int productId, byte quantity)
        {
            try
            {
                // Valider input gennem domæneprimitivet
                var validatedQuantity = new Quantity(quantity);

                var product = _productRepository.GetProductById(productId);

                var cart = GetCart();

                if (cart.OrderDetails.TryGetValue(productId, out var cartLine))
                {
                    cartLine.AddQuantity(validatedQuantity);
                }
                else
                {
                    cartLine = new CartLine()
                    {
                        Discount = 0.0F,
                        ProductId = productId,
                        Quantity = validatedQuantity.Value,
                        Product = product,
                        UnitPrice = product.UnitPrice
                    };

                    cart.OrderDetails.Add(productId, cartLine);
                }

                HttpContext.Session.Set("Cart", cart);

                return RedirectToAction("Index");
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest($"Du kan højst have {CartQuantity.Maximum} stk. af samme vare i kurven.");
            }
        }


        [HttpGet("{productId}")]
        public IActionResult RemoveOrder(int productId)
        {
            try
            {
                var cart = GetCart();

                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    return View(
                        "RemoveOrderError",
                        string.Format(
                            "Product {0} was not found in your cart.",
                            productId));
                }

                cart.OrderDetails.Remove(productId);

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