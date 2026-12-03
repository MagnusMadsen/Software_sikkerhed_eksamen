using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    // Definerer URL-strukturen ud fra controllerens navn og metode.
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        // Repository til at hente produktinformation.
        private readonly ProductRepository _productRepository;

        // Dependency Injection af ProductRepository.
        public CartController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Henter brugerens indkøbskurv fra sessionen.
        private Cart GetCart()
        {
            HttpContext.Session.TryGet<Cart>("Cart", out var cart);

            // Opretter en ny indkøbskurv, hvis der ikke findes en.
            if (cart == null)
            {
                cart = new Cart();
            }

            return cart;
        }

        // Returnerer visningen af brugerens indkøbskurv.
        public IActionResult Index()
        {
            return View(GetCart());
        }

        // Modtager et HTTP POST-request med produkt-ID og antal.
        // Anvender int frem for byte, så større værdier kan valideres
        // af domæneprimitivet, inden de konverteres til byte.
        [HttpPost("{productId}")]
        public IActionResult AddOrder(int productId, int quantity)
        {
            // Kontroller om model binding er lykkedes.
            // Syntaktisk validering sikrer, at input kan konverteres
            // til de forventede datatyper.
            if (!ModelState.IsValid)
            {
                // Afviser ugyldigt input med HTTP 400,
                // inden indkøbskurven bliver ændret.
                return BadRequest("Ugyldigt input.");
            }

            try
            {
                // Valider input gennem domæneprimitivet.
                // Semantisk validering sikrer, at quantity
                // overholder domænets forretningsregel på 1-100.
                // Et Quantity-objekt kan kun oprettes med en gyldig værdi.
                var validatedQuantity = new Quantity(quantity);

                // Henter produktinformation fra repository.
                var product = _productRepository.GetProductById(productId);

                // Henter brugerens eksisterende indkøbskurv.
                var cart = GetCart();

                // NYT: Semantisk validering af kurvens samlede antal.
                // Kontrollerer, at det eksisterende antal varer
                // plus det nye antal ikke overstiger 250.
                // Afviser requestet, inden kurven bliver ændret.
                if (cart.TotalQuantity + validatedQuantity.Value > Cart.MaxTotalQuantity)
                {
                    return BadRequest("Kurven må maksimalt indeholde 250 varer.");
                }

                // Kontrollerer, om produktet allerede findes i kurven.
                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    // Opretter en ny ordrelinje for produktet.
                    var orderDetail = new OrderDetail()
                    {
                        // Produktet tilføjes uden rabat.
                        Discount = 0.0F,

                        // Identificerer produktet.
                        ProductId = productId,

                        // Anvender den validerede værdi fra domæneprimitivet.
                        Quantity = validatedQuantity.Value,

                        // Tilknytter produktinformationen.
                        Product = product,

                        // Henter prisen fra produktet frem for brugerens input.
                        UnitPrice = product.UnitPrice
                    };

                    // Tilføjer den nye ordrelinje til indkøbskurven.
                    cart.OrderDetails.Add(orderDetail.ProductId, orderDetail);
                }
                else
                {
                    // Henter den eksisterende ordrelinje for produktet.
                    var originalOrder = cart.OrderDetails[productId];

                    // Beregner summen af det eksisterende antal
                    // og det nye validerede antal.
                    var newQuantity =
                        originalOrder.Quantity +
                        validatedQuantity.Value;

                    // Valider den samlede mængde.
                    // Sikrer, at gentagne tilføjelser ikke kan omgå
                    // forretningsreglen om maksimalt 100 af samme produkt.
                    var validatedNewQuantity = new Quantity(newQuantity);

                    // Opdaterer først antallet, når den samlede mængde
                    // er blevet godkendt af domæneprimitivet.
                    originalOrder.Quantity = validatedNewQuantity.Value;
                }

                // Gemmer den opdaterede indkøbskurv i brugerens session.
                HttpContext.Session.Set("Cart", cart);

                // Omdirigerer brugeren til indkøbskurven.
                return RedirectToAction("Index");
            }
            catch (ArgumentOutOfRangeException)
            {
                // Håndterer exceptions ved ugyldige værdier.
                // Returnerer en kontrolleret HTTP 400-fejl frem for
                // at lade exceptionen fortsætte ukontrolleret.
                return BadRequest("Quantity skal være mellem 1 og 100.");
            }
        }

        // Modtager et HTTP GET-request til fjernelse af et produkt.
        [HttpGet("{productId}")]
        public IActionResult RemoveOrder(int productId)
        {
            try
            {
                // Henter brugerens indkøbskurv.
                var cart = GetCart();

                // Kontrollerer, om produktet findes i kurven.
                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    // Returnerer en fejlvisning, hvis produktet ikke findes.
                    return View(
                        "RemoveOrderError",
                        string.Format(
                            "Product {0} was not found in your cart.",
                            productId));
                }

                // Fjerner hele ordrelinjen for det pågældende produkt.
                cart.OrderDetails.Remove(productId);

                // Gemmer den opdaterede indkøbskurv i sessionen.
                HttpContext.Session.Set("Cart", cart);

                // Omdirigerer brugeren til visningen af indkøbskurven.
                Response.Redirect("~/ViewCart.aspx");
            }
            catch (Exception ex)
            {
                // Opfanger exceptions under fjernelse af produktet
                // og returnerer en fejlvisning med exceptionens besked.
                return View(
                    "RemoveOrderError",
                    string.Format(
                        "An error has occurred: {0}",
                        ex.Message));
            }

            // Omdirigerer brugeren til controllerens Index-metode.
            return RedirectToAction("Index");
        }
    }
}

