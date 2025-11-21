using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{
    public class ProductImageViewModel
    {
        [JsonPropertyName("idProductImage")]
        public string? IdProductImage { get; set; }

        [JsonPropertyName("productImage")]
        public string? ProductImage { get; set; }
    }
}
