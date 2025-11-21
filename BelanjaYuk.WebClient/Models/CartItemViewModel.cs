using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{
    public class CartItemViewModel
    {
        [JsonPropertyName("idCart")]
        public string IdCart { get; set; } = string.Empty;

        [JsonPropertyName("idUser")]
        public string IdUser { get; set; } = string.Empty;

        [JsonPropertyName("idProduct")]
        public string IdProduct { get; set; } = string.Empty;

        [JsonPropertyName("productName")]
        public string ProductName { get; set; } = string.Empty;

        [JsonPropertyName("categoryName")]
        public string CategoryName { get; set; } = string.Empty;

        [JsonPropertyName("sellerName")]
        public string SellerName { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal OriginalPrice { get; set; }

        [JsonPropertyName("discount")]
        public decimal Discount { get; set; }

        [JsonPropertyName("finalPrice")]
        public decimal FinalPrice { get; set; }

        [JsonPropertyName("qty")]
        public int Qty { get; set; }

        [JsonPropertyName("stock")]
        public int Stock { get; set; }

        [JsonPropertyName("productImage")]
        public string? ProductImage { get; set; }

        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { get; set; }

        [JsonIgnore] 
        public decimal DiscountPercentageRatio
        {
            get
            {
                if (OriginalPrice > 0 && Discount > 0)
                {
                    return Discount / OriginalPrice;
                }
                return 0;
            }
        }
    }
}

