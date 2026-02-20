using RedsysBizumDemo.Web.Services;

namespace RedsysBizumDemo.Tests;

public class RedsysSignatureTests
{
    private const string SignatureKey = "sq7HjrUOBfKmC576ILgskD5srU870gJ7";
    private const string Order = "1234567890";
    private const string MerchantParameters =
        "eyJEU19NRVJDSEFOVF9BTU9VTlQiOiI5OTkiLCJEU19NRVJDSEFOVF9PUkRFUiI6IjEyMzQ1Njc4OTAiLCJEU19NRVJDSEFOVF9NRVJDSEFOVENPREUiOiI5OTkwMDg4ODEiLCJEU19NRVJDSEFOVF9DVVJSRU5DWSI6Ijk3OCIsIkRTX01FUkNIQU5UX1RSQU5TQUNUSU9OVFlQRSI6IjAiLCJEU19NRVJDSEFOVF9URVJNSU5BTCI6IjEiLCJEU19NRVJDSEFOVF9NRVJDSEFOVFVSTCI6Imh0dHA6XC9cL3d3dy5wcnVlYmEuY29tXC91cmxOb3RpZmljYWNpb24ucGhwIiwiRFNfTUVSQ0hBTlRfVVJMT0siOiJodHRwOlwvXC93d3cucHJ1ZWJhLmNvbVwvdXJsT0sucGhwIiwiRFNfTUVSQ0hBTlRfVVJMS08iOiJodHRwOlwvXC93d3cucHJ1ZWJhLmNvbVwvdXJsS08ucGhwIn0";
    private const string ExpectedSignature =
        "Vjo02eSWq249IeZZp3R-ArFnGLhKY0OuzDDlx1BuVtZDC2yhczA7_11uZhsYzLZBCMFAz8u8uzGDX3AErHKmmw";

    [Fact]
    public void Sign_ShouldMatchOfficialRedsysExample()
    {
        var signature = RedsysSignature.Sign(MerchantParameters, Order, SignatureKey);
        Assert.Equal(ExpectedSignature, signature);
    }

    [Fact]
    public void Verify_ShouldReturnTrue_WithOfficialExample()
    {
        var isValid = RedsysSignature.Verify(ExpectedSignature, MerchantParameters, Order, SignatureKey);
        Assert.True(isValid);
    }
}
