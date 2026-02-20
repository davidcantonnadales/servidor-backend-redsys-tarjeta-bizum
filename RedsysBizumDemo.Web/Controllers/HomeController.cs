using System.Globalization;
using System.Security.Cryptography;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RedsysBizumDemo.Web.Models;
using RedsysBizumDemo.Web.Services;

namespace RedsysBizumDemo.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPaymentStore _paymentStore;

    public HomeController(IPaymentStore paymentStore)
    {
        _paymentStore = paymentStore;
    }

    public IActionResult Index()
    {
        var model = new CheckoutRequest
        {
            AmountEuros = 12.50m,
            Order = BuildOrder(),
            ProductDescription = "Pedido demo Redsys",
            MerchantData = "source=demo"
        };

        ViewBag.Notifications = _paymentStore.GetRecent(15);
        return View(model);
    }

    [HttpGet("payments/notifications")]
    public IActionResult Notifications()
    {
        return Json(_paymentStore.GetRecent(50));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static string BuildOrder()
    {
        var basePart = DateTime.UtcNow.ToString("MMddHHmmss", CultureInfo.InvariantCulture);
        var suffix = RandomNumberGenerator.GetInt32(0, 256).ToString("X2", CultureInfo.InvariantCulture);
        return $"{basePart}{suffix}";
    }
}
