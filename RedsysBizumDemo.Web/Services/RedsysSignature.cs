using System.Security.Cryptography;
using System.Text;

namespace RedsysBizumDemo.Web.Services;

public static class RedsysSignature
{
    public static string Sign(string merchantParameters, string order, string signatureKey)
    {
        if (string.IsNullOrWhiteSpace(merchantParameters))
        {
            throw new ArgumentException("Merchant parameters are required.", nameof(merchantParameters));
        }

        if (string.IsNullOrWhiteSpace(order))
        {
            throw new ArgumentException("Order is required.", nameof(order));
        }

        var keyBytes = BuildAesKey(signatureKey);
        var derivedKey = DiversifyKey(order, keyBytes);
        var derivedKeyBase64 = Convert.ToBase64String(derivedKey);
        var hmacKey = Encoding.UTF8.GetBytes(derivedKeyBase64);

        using var hmac = new HMACSHA512(hmacKey);
        var macBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(merchantParameters));
        return Base64UrlEncode(macBytes);
    }

    public static bool Verify(string receivedSignature, string merchantParameters, string order, string signatureKey)
    {
        var expected = Sign(merchantParameters, order, signatureKey);
        return SecureEquals(receivedSignature, expected);
    }

    public static bool SecureEquals(string left, string right)
    {
        var a = NormalizeSignature(left);
        var b = NormalizeSignature(right);

        var aBytes = Encoding.ASCII.GetBytes(a);
        var bBytes = Encoding.ASCII.GetBytes(b);

        return CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
    }

    public static string Base64UrlEncode(byte[] data)
    {
        return Convert.ToBase64String(data)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static byte[] Base64UrlDecode(string value)
    {
        var normalized = value.Trim()
            .Replace('-', '+')
            .Replace('_', '/');

        switch (normalized.Length % 4)
        {
            case 2:
                normalized += "==";
                break;
            case 3:
                normalized += "=";
                break;
        }

        return Convert.FromBase64String(normalized);
    }

    private static string NormalizeSignature(string value)
    {
        return value.Trim()
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    private static byte[] BuildAesKey(string signatureKey)
    {
        if (string.IsNullOrWhiteSpace(signatureKey) || signatureKey.Length < 16)
        {
            throw new InvalidOperationException("Invalid Redsys signature key.");
        }

        var first16Chars = signatureKey[..16];
        return Encoding.UTF8.GetBytes(first16Chars);
    }

    private static byte[] DiversifyKey(string order, byte[] keyBytes)
    {
        using var aes = Aes.Create();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = keyBytes;
        aes.IV = new byte[16];

        var orderBytes = Encoding.UTF8.GetBytes(order);
        using var encryptor = aes.CreateEncryptor();
        return encryptor.TransformFinalBlock(orderBytes, 0, orderBytes.Length);
    }
}
