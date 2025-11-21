using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.WebClient.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Nama depan wajib diisi.")]
        [Display(Name = "Nama Depan")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Nama hanya boleh berisi huruf dan spasi.")]
        public string Firstname { get; set; } = string.Empty;

        [Display(Name = "Nama Belakang")]
        [RegularExpression(@"^[a-zA-Z\s]*$", ErrorMessage = "Nama hanya boleh berisi huruf dan spasi.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Username wajib diisi.")]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Username harus 5–30 karakter.")]
        [RegularExpression(@"^[a-z0-9_]+$", ErrorMessage = "Gunakan huruf kecil, angka, dan tanda '_' saja.")]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nomor HP wajib diisi.")]
        [RegularExpression(@"^(?:\+628|08)[0-9]{8,11}$", ErrorMessage = "Nomor HP tidak valid (format 08... atau +628...).")]
        [Display(Name = "No. HP")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kata sandi wajib diisi.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Kata sandi minimal 8 karakter.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Kata sandi harus mengandung huruf besar, huruf kecil, dan angka.")]
        [DataType(DataType.Password)]
        [Display(Name = "Kata Sandi")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmasi sandi wajib diisi.")]
        [DataType(DataType.Password)]
        [Display(Name = "Konfirmasi Sandi")]
        [Compare("Password", ErrorMessage = "Konfirmasi sandi tidak sama dengan kata sandi.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Lahir")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Jenis kelamin wajib dipilih.")]
        [Display(Name = "Jenis Kelamin")]
        public string? IdGender { get; set; }

        [Display(Name = "Alamat Lengkap")]
        public string? AlamatLengkap { get; set; }

        [Display(Name = "Provinsi")]
        public string? Provinsi { get; set; }

        [Display(Name = "Kota/Kabupaten")]
        public string? Kota { get; set; }

        [Display(Name = "Kecamatan")]
        public string? Kecamatan { get; set; }

        [RegularExpression(@"^\d{5}$", ErrorMessage = "Kode pos harus 5 digit angka.")]
        [Display(Name = "Kode Pos")]
        public string? KodePos { get; set; }
    }
}