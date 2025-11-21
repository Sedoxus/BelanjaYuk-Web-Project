using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{
    public class SellerProductViewModel
    {
        [JsonPropertyName("idProduct")]
        public string IdProduct { get; set; } = string.Empty;

        [JsonPropertyName("productName")]
        public string? ProductName { get; set; }

        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        [JsonPropertyName("stock")] 
        public int? Qty { get; set; }

        [JsonPropertyName("productImages")]
        public List<ProductImageViewModel> ProductImages { get; set; } = new();
        public string FirstImage => ProductImages?.FirstOrDefault()?.ProductImage ?? string.Empty;
    }
}