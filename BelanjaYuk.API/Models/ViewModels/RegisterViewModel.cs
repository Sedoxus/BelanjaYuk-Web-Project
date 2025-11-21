using System.ComponentModel.DataAnnotations;


namespace BelanjaYuk.API.Models.ViewModels
{
    public class RegisterViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Nama hanya boleh berisi huruf dan spasi.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username wajib diisi.")]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Username harus 5–30 karakter.")]
        [RegularExpression(@"^[a-z0-9_]+$", ErrorMessage = "Gunakan huruf kecil, angka, dan tanda '_' saja.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nomor HP wajib diisi.")]
        [RegularExpression(@"^(?:\+628|08)[0-9]{8,11}$", ErrorMessage = "Nomor HP tidak valid (gunakan format Indonesia).")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kata sandi wajib diisi.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Kata sandi minimal 8 karakter.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Kata sandi harus mengandung huruf besar, huruf kecil, dan angka.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmasi sandi wajib diisi.")]
        [Compare("Password", ErrorMessage = "Konfirmasi sandi tidak sama dengan kata sandi.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
        public DateTime? DOB { get; set; }

        [StringLength(36, ErrorMessage = "ID Gender tidak boleh lebih dari 36 karakter.")]
        public string? IdGender { get; set; }

        public string? FullAddress { get; set; }
        public string? Province { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }

        [RegularExpression(@"^\d{5}$", ErrorMessage = "Kode pos harus 5 digit angka.")]
        public string? PostalCode { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var today = DateTime.Today;
            var age = today.Year - DOB.Value.Year;
            if (DOB > today.AddYears(-age)) age--;

            if (DOB > today)
                yield return new ValidationResult("Tanggal lahir tidak boleh lebih dari hari ini.", new[] { nameof(DOB) });

            if (age < 13)
                yield return new ValidationResult("Minimal umur 13 tahun.", new[] { nameof(DOB) });

            if (!string.IsNullOrWhiteSpace(FullAddress))
            {
                if (FullAddress.Length < 10)
                    yield return new ValidationResult("Alamat minimal 10 karakter.", new[] { nameof(FullAddress) });

                if (string.IsNullOrWhiteSpace(Province) ||
                    string.IsNullOrWhiteSpace(City) ||
                    string.IsNullOrWhiteSpace(District))
                    yield return new ValidationResult("Provinsi, Kota, dan Kecamatan wajib diisi jika alamat diisi.");
            }
        }
    }
}