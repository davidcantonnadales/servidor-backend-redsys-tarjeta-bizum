namespace RedsysBizumDemo.Web.Models;

public class PaymentNotificationRecord
{
    public string Order { get; set; } = string.Empty;
    public string? ResponseCode { get; set; }
    public bool IsAuthorised { get; set; }
    public bool IsSignatureValid { get; set; }
    public DateTime ReceivedAtUtc { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Amount { get; set; }
}
