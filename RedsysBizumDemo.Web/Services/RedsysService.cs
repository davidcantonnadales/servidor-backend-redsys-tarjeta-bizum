using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RedsysBizumDemo.Web.Configuration;
using RedsysBizumDemo.Web.Models;

namespace RedsysBizumDemo.Web.Services;

public class RedsysService : IRedsysService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly RedsysOptions _options;

    public RedsysService(IOptions<RedsysOptions> options)
    {
        _options = options.Value;
    }

    public RedsysRedirectData CreateRedirectData(CheckoutRequest request, RedsysCallbackUrls callbackUrls)
    {
        if (request.AmountEuros is null || request.AmountEuros <= 0)
        {
            throw new InvalidOperationException("Amount must be greater than zero.");
        }

        var order = request.Order.Trim().ToUpperInvariant();
        var amountInCents = Convert.ToInt64(
            decimal.Round(request.AmountEuros.Value * 100m, 0, MidpointRounding.AwayFromZero),
            CultureInfo.InvariantCulture);

        var parameters = new Dictionary<string, string>
        {
            ["DS_MERCHANT_AMOUNT"] = amountInCents.ToString(CultureInfo.InvariantCulture),
            ["DS_MERCHANT_ORDER"] = order,
            ["DS_MERCHANT_MERCHANTCODE"] = _options.MerchantCode,
            ["DS_MERCHANT_CURRENCY"] = "978",
            ["DS_MERCHANT_TRANSACTIONTYPE"] = "0",
            ["DS_MERCHANT_TERMINAL"] = _options.Terminal,
            ["DS_MERCHANT_MERCHANTURL"] = callbackUrls.MerchantUrl,
            ["DS_MERCHANT_URLOK"] = callbackUrls.UrlOk,
            ["DS_MERCHANT_URLKO"] = callbackUrls.UrlKo,
            ["DS_MERCHANT_PRODUCTDESCRIPTION"] = request.ProductDescription.Trim()
        };

        if (!string.IsNullOrWhiteSpace(request.MerchantData))
        {
            parameters["DS_MERCHANT_MERCHANTDATA"] = request.MerchantData.Trim();
        }

        if (request.PaymentMethod == CheckoutPaymentMethod.Bizum)
        {
            parameters["DS_MERCHANT_PAYMETHODS"] = "z";
        }

        var json = JsonSerializer.Serialize(parameters, JsonOptions);
        var merchantParameters = RedsysSignature.Base64UrlEncode(Encoding.UTF8.GetBytes(json));
        var signature = RedsysSignature.Sign(merchantParameters, order, _options.SignatureKey);

        return new RedsysRedirectData
        {
            GatewayUrl = _options.UseSandbox ? _options.SandboxGatewayUrl : _options.ProductionGatewayUrl,
            SignatureVersion = "HMAC_SHA512_V2",
            MerchantParameters = merchantParameters,
            Signature = signature
        };
    }

    public RedsysValidationResult ValidateResponse(string merchantParameters, string signature)
    {
        var validationResult = new RedsysValidationResult();

        try
        {
            var response = ParseMerchantParameters(merchantParameters);
            var order = TryGet(response, "Ds_Order", "DS_ORDER", "DS_MERCHANT_ORDER");
            var responseCode = TryGet(response, "Ds_Response", "DS_RESPONSE");

            if (string.IsNullOrWhiteSpace(order))
            {
                validationResult.Message = "Missing order in merchant parameters.";
                validationResult.Parameters = response;
                return validationResult;
            }

            var isSignatureValid = RedsysSignature.Verify(signature, merchantParameters, order, _options.SignatureKey);
            validationResult.IsSignatureValid = isSignatureValid;
            validationResult.Order = order;
            validationResult.ResponseCode = responseCode;
            validationResult.IsAuthorised = IsAuthorised(responseCode);
            validationResult.Parameters = response;
            validationResult.Message = isSignatureValid ? "Signature verified." : "Invalid signature.";

            return validationResult;
        }
        catch (Exception ex)
        {
            validationResult.Message = $"Error validating response: {ex.Message}";
            return validationResult;
        }
    }

    private static Dictionary<string, string> ParseMerchantParameters(string merchantParameters)
    {
        var bytes = RedsysSignature.Base64UrlDecode(merchantParameters);
        var json = Encoding.UTF8.GetString(bytes);
        using var document = JsonDocument.Parse(json);

        var output = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var property in document.RootElement.EnumerateObject())
        {
            output[property.Name] = property.Value.ToString();
        }

        return output;
    }

    private static string? TryGet(IReadOnlyDictionary<string, string> values, params string[] keys)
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

    private static bool IsAuthorised(string? responseCode)
    {
        if (!int.TryParse(responseCode, NumberStyles.Integer, CultureInfo.InvariantCulture, out var code))
        {
            return false;
        }

        return code >= 0 && code <= 99;
    }
}
