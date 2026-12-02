using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    // Controllerens og metodens navne danner adressen, fx /Cart/Index.
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        private readonly ProductRepository _productRepository;

        // Constructor injection af ProductRepository 
        public CartController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Henter kurven fra sessionen, hvis den ikke findes oprettes en ny
        private Cart GetCart()
        {
            // "Cart" er nøglen i sessionen. Den fundne kurv lægges i variablen cart.
            HttpContext.Session.TryGet<Cart>("Cart", out var cart);
            if(cart == null)
            {
                cart = new Cart();
            }
            return cart;
        }

        // Viser siden, kurven og dens indhold 
        public IActionResult Index()
        {
            // Kurven sendes som model til Views/Cart/Index.cshtml.
            return View(GetCart());
        }

        // Produktformularen sender antallet med POST og produktets id i adressen.
        [HttpPost("{productId}")]
        public IActionResult AddOrder(int productId, short quantity)
        {
            const string quantityLimitMessage = "Du kan højst have 100 stk. af samme vare i kurven.";

            // input validering af quantity så vi kun kan tilføje mellem 1 og 100 produkter til kurven
            if(quantity < 1)
            {
                // Send browseren tilbage til produktsiden ved et ugyldigt antal.
                return RedirectToAction("Details", "Product", new { productId = productId, quantity = quantity });
            }

            if(quantity > 100)
            {
                TempData["CartQuantityError"] = quantityLimitMessage;
                return RedirectToAction("Details", "Product", new { productId = productId, quantity = quantity });
            }

            // Hent varen fra databasen. Det er herfra, vi får stykprisen.
            var product = _productRepository.GetProductById(productId);
            
            var cart = GetCart();
            // Kurven gemmer én varelinje pr. produkt med productId som nøgle.
            if(!cart.OrderDetails.ContainsKey(productId))
            {
                // Opret en ny varelinje med det indsendte antal og nul rabat.
                var orderDetail = new OrderDetail()
                {
                    Discount = 0.0F,
                    ProductId = productId,
                    Quantity = quantity,
                    Product = product,
                    UnitPrice = product.UnitPrice
                };
                cart.OrderDetails.Add(orderDetail.ProductId, orderDetail);
            }
            else
            {
                var originalOrder = cart.OrderDetails[productId];
                // Regn i int, så summen kan tjekkes, før den gemmes som short.
                int nytAntal = originalOrder.Quantity + quantity;

                // input validering af quantity så der kun kan være mellem 1 og 100 produkter i kurven
                // Grænsen på 100 gælder antallet af denne ene vare.
                if(nytAntal < 1)
                {
                    return RedirectToAction("Details", "Product", new { productId = productId, quantity = quantity });
                }

                if(nytAntal > 100)
                {
                    TempData["CartQuantityError"] = quantityLimitMessage;
                    return RedirectToAction("Details", "Product", new { productId = productId, quantity = quantity });
                }

                originalOrder.Quantity = (short)nytAntal;
            }

            // Gem kurven i sessionen, så næste request kan hente den.
            HttpContext.Session.Set("Cart", cart);

            // Send browseren til Index, som viser den opdaterede kurv.
            return RedirectToAction("Index");
        }

        // Linket "remove" kalder metoden med produktets id i adressen.
        [HttpGet("{productId}")]
        public IActionResult RemoveOrder(int productId)
        {
            try
            {
                var cart = GetCart();
                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    // Vis fejlsiden, hvis den valgte vare mangler i kurven.
                    return View("RemoveOrderError", string.Format("Product {0} was not found in your cart.", productId));
                }

                // Fjern hele varelinjen og gem resten af kurven i sessionen.
                cart.OrderDetails.Remove(productId);
                HttpContext.Session.Set("Cart", cart);

                // Sæt først en redirect til den gamle adresse ViewCart.aspx.
                Response.Redirect("~/ViewCart.aspx");
            }
            catch (Exception ex)
            {
                // Hvis noget i try-blokken fejler, vises fejlbeskeden på fejlsiden.
                return View("RemoveOrderError", string.Format("An error has occurred: {0}", ex.Message));
            }

            // MVC bruger denne redirect til Index som det endelige svar ved succes.
            return RedirectToAction("Index");
        }
    }
}