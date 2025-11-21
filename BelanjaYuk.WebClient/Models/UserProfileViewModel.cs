using System.Text.Json.Serialization;

namespace BelanjaYuk.WebClient.Models
{
    public class UserProfileViewModel
    {
        [JsonPropertyName("idUser")]
        public string IdUser { get; set; } = string.Empty;

        [JsonPropertyName("userName")]
        public string? Username { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phoneNumber")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();

        [JsonPropertyName("dob")]
        public DateTime? DOB { get; set; }

        [JsonPropertyName("gender")]
        public GenderViewModel? GenderInfo { get; set; }

        [JsonIgnore]
        public string? Gender => GenderInfo?.GenderName;

        [JsonPropertyName("homeAddresses")]
        public List<AddressViewModel> Addresses { get; set; } = new();
    }

    public class GenderViewModel
    {
        [JsonPropertyName("genderName")]
        public string? GenderName { get; set; }
    }

    public class AddressViewModel
    {
        [JsonPropertyName("idHomeAddress")]
        public string IdAddress { get; set; } = string.Empty;

        [JsonPropertyName("homeAddressDesc")]
        public string? FullAddress { get; set; }

        [JsonPropertyName("provinsi")]
        public string? Province { get; set; }

        [JsonPropertyName("kotaKabupaten")]
        public string? City { get; set; }

        [JsonPropertyName("kecamatan")]
        public string? District { get; set; }

        [JsonPropertyName("kodePos")]
        public string? PostalCode { get; set; }

        [JsonPropertyName("isPrimaryAddress")]
        public bool IsMain { get; set; }
        public string RecipientName { get; set; } = "Penerima";
        public string PhoneNumber { get; set; } = "08123456789";
    }
}