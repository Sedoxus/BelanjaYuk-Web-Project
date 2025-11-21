using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace BelanjaYuk.WebClient.Models
{
   
    public class ProductCreateDto
    {
        [JsonPropertyName("idUserSeller")]
        public string IdUserSeller { get; set; }

        [JsonPropertyName("productName")]
        public string ProductName { get; set; }

        [JsonPropertyName("idCategory")]
        public string IdCategory { get; set; }

        [JsonPropertyName("productDesc")]
        public string ProductDesc { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("discountPercentage")]
        public decimal DiscountPercentage { get; set; }

        [JsonPropertyName("stock")]
        public int Stock { get; set; }

        [JsonPropertyName("productImagesBase64")]
        public List<string> ProductImagesBase64 { get; set; } = new List<string>();
    }
}