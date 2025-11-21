using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{

    public class TransactionPayload
    {
        [JsonPropertyName("idBuyerTransaction")]
        public string IdBuyerTransaction { get; set; }

        [JsonPropertyName("idUser")]
        public string IdUser { get; set; }

        [JsonPropertyName("idPayment")]
        public string IdPayment { get; set; }

        [JsonPropertyName("finalPrice")]
        public decimal FinalPrice { get; set; }

        [JsonPropertyName("transactionDetails")]
        public List<TransactionDetailPayload> TransactionDetails { get; set; } = new();
    }
}
