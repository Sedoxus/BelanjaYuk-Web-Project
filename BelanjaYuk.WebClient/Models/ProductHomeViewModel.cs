using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{

    public class ProductHomeViewModel
    {
        [JsonPropertyName("idProduct")]
        public string IdProduct { get; set; } = string.Empty;

        [JsonPropertyName("productName")]
        public string? ProductName { get; set; }

        [JsonPropertyName("productDesc")]
        public string? ProductDesc { get; set; }

        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        [JsonPropertyName("stock")]
        public int? Stock { get; set; }

        [JsonPropertyName("discount")]
        public decimal? Discount { get; set; }

        [JsonPropertyName("category")]
        public ProductCategoryViewModel? Category { get; set; }

        [JsonPropertyName("productImages")]
        public List<ProductImageViewModel> ProductImages { get; set; } = new();
    }

    public class ProductCategoryViewModel
    {
        [JsonPropertyName("categoryName")]
        public string? CategoryName { get; set; }
    }

}
