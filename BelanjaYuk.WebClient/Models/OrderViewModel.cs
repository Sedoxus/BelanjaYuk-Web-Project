using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{
    public class OrderViewModel
    {
        [JsonPropertyName("idBuyerTransaction")]
        public string IdBuyerTransaction { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;

        [JsonPropertyName("finalPrice")]
        public decimal FinalPrice { get; set; }

        [JsonPropertyName("datein")]
        public DateTime TransactionDate { get; set; }

        [JsonPropertyName("transactionDetails")]
        public List<OrderDetailViewModel> Items { get; set; } = new();
    }


    public class OrderDetailViewModel
    {
        [JsonPropertyName("idBuyerTransactionDetail")]
        public string IdBuyerTransactionDetail { get; set; } = string.Empty;

        [JsonPropertyName("priceOfProduct")]
        public decimal PriceProduct { get; set; } 

        [JsonPropertyName("qty")]
        public int Qty { get; set; }

        [JsonPropertyName("rating")]
        public int? Rating { get; set; }

        [JsonPropertyName("ratingComment")]
        public string? RatingComment { get; set; }

        [JsonPropertyName("product")]
        public OrderProductViewModel? Product { get; set; }

        public string ProductName => Product?.ProductName ?? "Produk tidak ditemukan";
    }

    public class OrderProductViewModel
    {
        [JsonPropertyName("idProduct")]
        public string? IdProduct { get; set; }

        [JsonPropertyName("productName")]
        public string? ProductName { get; set; }

        [JsonPropertyName("productImages")]
        public List<ProductImageViewModel>? ProductImages { get; set; }

        public string FirstImage => ProductImages?.FirstOrDefault()?.ProductImage ?? string.Empty;
    }
}
