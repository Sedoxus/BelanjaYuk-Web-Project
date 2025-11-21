using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{

    public class TransactionDetailPayload
    {
        [JsonPropertyName("idBuyerTransactionDetail")]
        public string IdBuyerTransactionDetail { get; set; }

        [JsonPropertyName("idProduct")]
        public string IdProduct { get; set; }

        [JsonPropertyName("qty")]
        public int Qty { get; set; }

        [JsonPropertyName("priceOfProduct")]
        public decimal PriceOfProduct { get; set; }

        [JsonPropertyName("discountProduct")]
        public decimal DiscountProduct { get; set; }
    }
}
