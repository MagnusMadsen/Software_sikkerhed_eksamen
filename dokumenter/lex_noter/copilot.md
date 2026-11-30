# Implementering af Domain Primitive til validering af ordreantal

## Beskrivelse

Under analysen af webshoppen blev der identificeret et misbrugstilfælde, hvor en bruger eller angriber kunne forsøge at indsætte ugyldige værdier i ordrelinjer ved at angive negative antal eller ekstremt høje antal.

Dette kan medføre fejl i lagerstyringen og kompromittere dataintegriteten.

---

# STRIDE-analyse

| Felt | Værdi |
|--------|--------|
| Misbrugstilfælde | Ændring af ordreantal til ugyldige værdier |
| Berørt systemdel | Indkøbskurv og ordrehåndtering |
| STRIDE-kategori | Tampering |
| CIA-egenskab | Integrity |

## Begrundelse

Angriberen forsøger at manipulere forretningsdata ved at indsætte ugyldige værdier i systemet.

Eksempler:

```text
-5 varer
-100 varer
9999 varer
```

Dette kan medføre inkonsistente data og fejl i lagerstyringen.

---

# Teknisk foranstaltning

For at afhjælpe truslen blev der implementeret et Domain Primitive kaldet `Quantity`.

Formålet er at flytte valideringen ind i domænelaget, så reglerne håndhæves centralt og ikke kun i brugergrænsefladen.

---

# Quantity.cs

Filplacering:

```text
WebGoatCore/Models/Quantity.cs
```

Implementering:

```csharp
using System;

namespace WebGoatCore.Models
{
    public sealed class Quantity
    {
        public int Value { get; }

        public Quantity(int value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være negativ.");
            }

            if (value > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity må ikke være større end 100.");
            }

            Value = value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
```

---

# Valideringsregler

Følgende regler håndhæves af Domain Primitivet:

| Input | Resultat |
|---------|----------|
| 0 | Tilladt |
| 1 - 100 | Tilladt |
| Under 0 | Afvist |
| Over 100 | Afvist |

---

# Anvendelse i CartController

Brugerinput valideres ved oprettelse af ordrelinjer.

Fil:

```text
WebGoatCore/Controllers/CartController.cs
```

### Implementering

```csharp
[HttpPost("{productId}")]
public IActionResult AddOrder(int productId, int quantity)
{
    try
    {
        var validatedQuantity = new Quantity(quantity);

        var product = _productRepository.GetProductById(productId);

        var cart = GetCart();

        if (!cart.OrderDetails.ContainsKey(productId))
        {
            var orderDetail = new OrderDetail()
            {
                Discount = 0.0F,
                ProductId = productId,
                Quantity = (short)validatedQuantity.Value,
                Product = product,
                UnitPrice = product.UnitPrice
            };

            cart.OrderDetails.Add(orderDetail.ProductId, orderDetail);
        }
        else
        {
            var originalOrder = cart.OrderDetails[productId];

            originalOrder.Quantity =
                (short)(originalOrder.Quantity + validatedQuantity.Value);
        }

        HttpContext.Session.Set("Cart", cart);

        return RedirectToAction("Index");
    }
    catch (ArgumentOutOfRangeException)
    {
        return BadRequest("Quantity skal være mellem 0 og 100.");
    }
}
```

---

# Hvorfor OrderDetail ikke blev ændret

Der blev først forsøgt følgende løsning:

```csharp
public Quantity Quantity { get; set; }
```

i modellen `OrderDetail`.

Dette medførte fejl i Entity Framework Core.

Fejlmeddelelsen var:

```text
InvalidOperationException:
No suitable constructor was found for entity type 'Quantity'.
```

Årsagen er, at Entity Framework forsøgte at behandle `Quantity` som en database-entitet og ikke som et Domain Primitive.

For at bevare kompatibiliteten med den eksisterende database blev `OrderDetail` derfor beholdt med følgende datatype:

```csharp
public short Quantity { get; set; }
```

Domæneprimitivet bruges udelukkende til validering af input før data gemmes.

---

# Test af løsningen

## Gyldige værdier

Følgende værdier accepteres:

```text
1
10
50
100
```

Resultat:

```text
Ordre oprettes korrekt.
```

---

## Ugyldige værdier

Følgende værdier afvises:

```text
-1
-10
101
999
```

Resultat:

```text
ArgumentOutOfRangeException
```

eller

```text
Quantity skal være mellem 0 og 100.
```

---

# Fordele ved løsningen

- Centraliseret validering.
- Beskytter systemet mod manipulation af ordredata.
- Forhindrer negative værdier.
- Forhindrer urealistisk høje værdier.
- Opretholder dataintegritet.
- Kræver ingen ændringer i databasen.
- Kompatibel med Entity Framework Core.

---

# Konklusion

Ved at indføre Domain Primitivet `Quantity` er valideringen flyttet fra brugergrænsefladen til domænelaget.

Alle værdier kontrolleres før de anvendes i forretningslogikken, hvilket forhindrer manipulation af ordreantal og reducerer risikoen for Tampering-angreb.

Løsningen beskytter dermed systemets integritet og sikrer, at ordre- og lagerdata altid overholder de forretningsmæssige regler om, at antal skal være mellem 0 og 100.