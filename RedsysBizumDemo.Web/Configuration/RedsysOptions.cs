using System.ComponentModel.DataAnnotations;

namespace RedsysBizumDemo.Web.Configuration;

public class RedsysOptions
{
    public const string SectionName = "Redsys";

    [Required]
    public string MerchantCode { get; set; } = string.Empty;

    [Required]
    public string Terminal { get; set; } = "001";

    [Required]
    public string SignatureKey { get; set; } = string.Empty;

    public bool UseSandbox { get; set; } = true;

    [Required]
    public string NotificationBaseUrl { get; set; } = "https://localhost:5001";

    public string SandboxGatewayUrl { get; set; } = "https://sis-t.redsys.es:25443/sis/realizarPago";

    public string ProductionGatewayUrl { get; set; } = "https://sis.redsys.es/sis/realizarPago";
}
