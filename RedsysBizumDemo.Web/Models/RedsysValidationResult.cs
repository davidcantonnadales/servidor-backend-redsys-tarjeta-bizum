namespace RedsysBizumDemo.Web.Models;

public class RedsysValidationResult
{
    public bool IsSignatureValid { get; set; }
    public bool IsAuthorised { get; set; }
    public string? Order { get; set; }
    public string? ResponseCode { get; set; }
    public string? Message { get; set; }
    public IReadOnlyDictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
}
