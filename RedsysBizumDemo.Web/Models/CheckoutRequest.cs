using System.ComponentModel.DataAnnotations;

namespace RedsysBizumDemo.Web.Models;

public class CheckoutRequest
{
    [Display(Name = "Importe (EUR)")]
    [Required]
    public decimal? AmountEuros { get; set; }

    [Display(Name = "Pedido")]
    [Required]
    [RegularExpression(@"^\d{4}[A-Za-z0-9]{0,8}$", ErrorMessage = "El pedido debe empezar por 4 digitos y tener maximo 12 caracteres alfanumericos.")]
    public string Order { get; set; } = string.Empty;

    [Display(Name = "Descripcion del producto")]
    [Required]
    [StringLength(125)]
    public string ProductDescription { get; set; } = string.Empty;

    [Display(Name = "Datos de comercio (opcional)")]
    [StringLength(1024)]
    public string? MerchantData { get; set; }

    [Display(Name = "Metodo de pago")]
    public CheckoutPaymentMethod PaymentMethod { get; set; } = CheckoutPaymentMethod.Card;
}
