using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{
    public class LoginResponseViewModel
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        [JsonPropertyName("user")]
        public UserInfoViewModel? User { get; set; }

        [JsonPropertyName("sellerInfo")]
        public SellerInfoViewModel? SellerInfo { get; set; }

    }

    public class UserInfoViewModel
    {
        [JsonPropertyName("idUser")]
        public string IdUser { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; } = string.Empty;

        [JsonPropertyName("userName")]
        public string UserName { get; set; } = string.Empty;
    }

    public class SellerInfoViewModel
    {
        [JsonPropertyName("idUserSeller")]
        public string IdUserSeller { get; set; } = string.Empty;

        [JsonPropertyName("storeName")]
        public string StoreName { get; set; } = string.Empty;
    }
}
