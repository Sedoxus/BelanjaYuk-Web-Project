using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{

    public class CategoryViewModel
    {

        [JsonPropertyName("idCategory")]
        public string IdCategory { get; set; } = string.Empty;

        [JsonPropertyName("categoryName")]
        public string CategoryName { get; set; } = string.Empty;
    }
}