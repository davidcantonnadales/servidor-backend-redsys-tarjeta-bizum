using RedsysBizumDemo.Web.Models;

namespace RedsysBizumDemo.Web.Services;

public interface IRedsysService
{
    RedsysRedirectData CreateRedirectData(CheckoutRequest request, RedsysCallbackUrls callbackUrls);
    RedsysValidationResult ValidateResponse(string merchantParameters, string signature);
}
