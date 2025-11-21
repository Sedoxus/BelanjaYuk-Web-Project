using System.Text.Json.Serialization;


namespace BelanjaYuk.WebClient.Models
{
  
    public class ApiCartViewModel
    {
        [JsonPropertyName("idBuyerCart")]
        public string IdBuyerCart { get; set; } = string.Empty;

        [JsonPropertyName("idUser")]
        public string IdUser { get; set; } = string.Empty;

        [JsonPropertyName("idProduct")]
        public string IdProduct { get; set; } = string.Empty;

        [JsonPropertyName("qty")]
        public int Qty { get; set; }

        [JsonPropertyName("product")]
        public ApiProductViewModel? Product { get; set; }
    }

    public class ApiProductViewModel
    {
        [JsonPropertyName("productName")]
        public string? ProductName { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("discount")]
        public decimal Discount { get; set; }

        [JsonPropertyName("category")]
        public ApiCategoryViewModel? Category { get; set; }

        [JsonPropertyName("stock")]
        public int Stock { get; set; }

        [JsonPropertyName("userSeller")]
        public ApiSellerViewModel? UserSeller { get; set; }

        [JsonPropertyName("productImages")]
        public List<ApiProductImageViewModel>? ProductImages { get; set; }
    }

    public class ApiCategoryViewModel
    {
        [JsonPropertyName("categoryName")]
        public string? CategoryName { get; set; }
    }

    public class ApiSellerViewModel
    {
        [JsonPropertyName("storeName")]
        public string? StoreName { get; set; }
    }

    public class ApiProductImageViewModel
    {
        [JsonPropertyName("productImage")]
        public string? ProductImage { get; set; }
    }
}