namespace RedsysBizumDemo.Web.Models;

public class RedsysRedirectData
{
    public string GatewayUrl { get; set; } = string.Empty;
    public string SignatureVersion { get; set; } = "HMAC_SHA512_V2";
    public string MerchantParameters { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
}
