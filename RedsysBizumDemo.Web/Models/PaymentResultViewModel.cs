namespace RedsysBizumDemo.Web.Models;

public class PaymentResultViewModel
{
    public string Title { get; set; } = string.Empty;
    public bool IsKoUrl { get; set; }
    public RedsysValidationResult? ValidationResult { get; set; }
}
