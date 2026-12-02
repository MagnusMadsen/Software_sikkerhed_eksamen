using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Session;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WebGoatCore;
using WebGoatCore.Controllers;
using WebGoatCore.Data;
using WebGoatCore.Models;
using Xunit;

namespace WebGoat.Tests;

public sealed class CartQuantityTests : IDisposable
{
    private const int ProductId = 1;
    private const string QuantityError = "CartQuantityError";
    private const string LimitMessage = "Du kan højst have 100 stk. af samme vare i kurven.";

    private readonly NorthwindContext _database;
    private readonly CartController _controller;

    public CartQuantityTests()
    {
        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        _database = new NorthwindContext(options);
        _database.Database.OpenConnection();
        _database.Database.EnsureCreated();
        _database.Products.Add(new Product
        {
            ProductId = ProductId,
            ProductName = "Test product",
            QuantityPerUnit = "1",
            UnitPrice = 10,
            Category = new Category { CategoryName = "Test category" },
            Supplier = new Supplier { CompanyName = "Test supplier", ContactName = "Test contact" },
        });
        _database.SaveChanges();
        _database.ChangeTracker.Clear();

        var context = new DefaultHttpContext
        {
            Session = new DistributedSession(
                new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())),
                sessionKey: "cart-test",
                idleTimeout: TimeSpan.FromMinutes(1),
                ioTimeout: TimeSpan.FromSeconds(1),
                tryEstablishSession: () => true,
                loggerFactory: NullLoggerFactory.Instance,
                isNewSessionKey: true),
        };
        _controller = new CartController(new ProductRepository(_database))
        {
            ControllerContext = new ControllerContext { HttpContext = context },
            TempData = new TempDataDictionary(context, new EmptyTempDataProvider()),
        };
    }

    [Theory]
    [InlineData((short)-1)]
    [InlineData((short)0)]
    public void AddOrderRejectsNonPositiveQuantities(short quantity)
    {
        AssertRedirectsToProduct(_controller.AddOrder(ProductId, quantity), quantity);
        Assert.False(_controller.TempData.ContainsKey(QuantityError));
        Assert.Null(_controller.HttpContext.Session.Get<Cart>("Cart"));
    }

    [Fact]
    public void AddOrderRejectsMoreThan100AtOnce()
    {
        AssertRedirectsToProduct(_controller.AddOrder(ProductId, 101), 101);
        Assert.Equal(LimitMessage, _controller.TempData[QuantityError]);
        Assert.Null(_controller.HttpContext.Session.Get<Cart>("Cart"));
    }

    [Theory]
    [InlineData((short)1)]
    [InlineData((short)100)]
    public void AddOrderAcceptsQuantitiesAtTheLimits(short quantity)
    {
        var redirect = Assert.IsType<RedirectToActionResult>(_controller.AddOrder(ProductId, quantity));

        Assert.Equal("Index", redirect.ActionName);
        Assert.False(_controller.TempData.ContainsKey(QuantityError));
        Assert.Equal(quantity, GetStoredQuantity());
    }

    [Fact]
    public void AddOrderRejectsMoreThan100InTotal()
    {
        _controller.AddOrder(ProductId, 99);
        _controller.AddOrder(ProductId, 1);
        Assert.Equal(100, GetStoredQuantity());

        AssertRedirectsToProduct(_controller.AddOrder(ProductId, 1), 1);
        Assert.Equal(LimitMessage, _controller.TempData[QuantityError]);
        Assert.Equal(100, GetStoredQuantity());
    }

    public void Dispose() => _database.Dispose();

    private short GetStoredQuantity()
    {
        var cart = Assert.IsType<Cart>(_controller.HttpContext.Session.Get<Cart>("Cart"));
        return cart.OrderDetails[ProductId].Quantity;
    }

    private static void AssertRedirectsToProduct(IActionResult result, short quantity)
    {
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Product", redirect.ControllerName);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(ProductId, redirect.RouteValues!["productId"]);
        Assert.Equal(quantity, redirect.RouteValues["quantity"]);
    }

    private sealed class EmptyTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
