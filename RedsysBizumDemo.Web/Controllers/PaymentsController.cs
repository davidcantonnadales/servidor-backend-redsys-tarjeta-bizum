using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RedsysBizumDemo.Web.Configuration;
using RedsysBizumDemo.Web.Models;
using RedsysBizumDemo.Web.Services;

namespace RedsysBizumDemo.Web.Controllers;

[Route("payments")]
public class PaymentsController : Controller
{
    private readonly IRedsysService _redsysService;
    private readonly IPaymentStore _paymentStore;
    private readonly RedsysOptions _options;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IRedsysService redsysService,
        IPaymentStore paymentStore,
        IOptions<RedsysOptions> options,
        ILogger<PaymentsController> logger)
    {
        _redsysService = redsysService;
        _paymentStore = paymentStore;
        _options = options.Value;
        _logger = logger;
    }

    [HttpPost("checkout")]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout([FromForm] CheckoutRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Notifications = _paymentStore.GetRecent(15);
            return View("~/Views/Home/Index.cshtml", request);
        }

        try
        {
            var callbackUrls = BuildCallbackUrls();
            var redirectData = _redsysService.CreateRedirectData(request, callbackUrls);
            return View("RedirectToRedsys", redirectData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error preparing Redsys checkout.");
            ModelState.AddModelError(string.Empty, $"No se pudo preparar el checkout: {ex.Message}");
            ViewBag.Notifications = _paymentStore.GetRecent(15);
            return View("~/Views/Home/Index.cshtml", request);
        }
    }

    [HttpPost("notification")]
    [IgnoreAntiforgeryToken]
    public IActionResult Notification([FromForm] RedsysCallbackRequest callback)
    {
        if (string.IsNullOrWhiteSpace(callback.Ds_MerchantParameters) ||
            string.IsNullOrWhiteSpace(callback.Ds_Signature))
        {
            return BadRequest("Missing callback fields.");
        }

        var validation = _redsysService.ValidateResponse(callback.Ds_MerchantParameters, callback.Ds_Signature);
        var record = new PaymentNotificationRecord
        {
            Order = validation.Order ?? "UNKNOWN",
            ResponseCode = validation.ResponseCode,
            IsAuthorised = validation.IsAuthorised,
            IsSignatureValid = validation.IsSignatureValid,
            ReceivedAtUtc = DateTime.UtcNow,
            PaymentMethod = TryGetValue(validation.Parameters, "Ds_Merchant_PayMethods", "DS_MERCHANT_PAYMETHODS"),
            Amount = TryGetValue(validation.Parameters, "Ds_Amount", "DS_AMOUNT")
        };
        _paymentStore.Upsert(record);

        _logger.LogInformation(
            "Redsys notification. Order={Order}, SignatureValid={SignatureValid}, Authorised={Authorised}, Response={ResponseCode}",
            record.Order,
            record.IsSignatureValid,
            record.IsAuthorised,
            record.ResponseCode);

        if (!validation.IsSignatureValid)
        {
            return BadRequest("Invalid signature.");
        }

        return Content("OK");
    }

    [HttpGet("result/ok")]
    public IActionResult ResultOk(
        [FromQuery(Name = "Ds_MerchantParameters")] string? merchantParameters,
        [FromQuery(Name = "Ds_Signature")] string? signature)
    {
        return BuildResultView("Pago completado", false, merchantParameters, signature);
    }

    [HttpGet("result/ko")]
    public IActionResult ResultKo(
        [FromQuery(Name = "Ds_MerchantParameters")] string? merchantParameters,
        [FromQuery(Name = "Ds_Signature")] string? signature)
    {
        return BuildResultView("Pago cancelado o rechazado", true, merchantParameters, signature);
    }

    [HttpPost("result/ok")]
    [IgnoreAntiforgeryToken]
    public IActionResult ResultOkPost([FromForm] RedsysCallbackRequest callback)
    {
        return BuildResultView("Pago completado", false, callback.Ds_MerchantParameters, callback.Ds_Signature);
    }

    [HttpPost("result/ko")]
    [IgnoreAntiforgeryToken]
    public IActionResult ResultKoPost([FromForm] RedsysCallbackRequest callback)
    {
        return BuildResultView("Pago cancelado o rechazado", true, callback.Ds_MerchantParameters, callback.Ds_Signature);
    }

    private IActionResult BuildResultView(string title, bool isKoUrl, string? merchantParameters, string? signature)
    {
        RedsysValidationResult? validation = null;
        if (!string.IsNullOrWhiteSpace(merchantParameters) && !string.IsNullOrWhiteSpace(signature))
        {
            validation = _redsysService.ValidateResponse(merchantParameters, signature);
        }

        var model = new PaymentResultViewModel
        {
            Title = title,
            IsKoUrl = isKoUrl,
            ValidationResult = validation
        };

        return View("Result", model);
    }

    private RedsysCallbackUrls BuildCallbackUrls()
    {
        var baseUrl = _options.NotificationBaseUrl.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = $"{Request.Scheme}://{Request.Host}";
        }

        return new RedsysCallbackUrls(
            MerchantUrl: $"{baseUrl}/payments/notification",
            UrlOk: $"{baseUrl}/payments/result/ok",
            UrlKo: $"{baseUrl}/payments/result/ko");
    }

    private static string? TryGetValue(IReadOnlyDictionary<string, string> values, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (values.TryGetValue(key, out var value))
            {
                return value;
            }
        }

        return null;
    }
}
