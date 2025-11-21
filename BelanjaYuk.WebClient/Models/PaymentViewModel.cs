using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{

    public class PaymentViewModel
    {
        [JsonPropertyName("idPayment")]
        public string IdPayment { get; set; } = string.Empty;

        [JsonPropertyName("paymentName")]
        public string? PaymentName { get; set; }
    }
}
