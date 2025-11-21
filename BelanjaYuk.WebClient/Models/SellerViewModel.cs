using System.ComponentModel.DataAnnotations;
namespace BelanjaYuk.WebClient.Models
{
    public class SellerViewModel
    {
        [Required(ErrorMessage = "Nama Toko wajib diisi.")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "Nama Toko harus 3-40 karakter.")]
        [Display(Name = "Nama Toko")]
        public string StoreName { get; set; } = string.Empty;

        [Required(ErrorMessage = "URL Toko wajib diisi.")]
        [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "URL hanya boleh huruf kecil, angka, dan tanda hubung (-).")]
        [Display(Name = "URL Toko")]
        public string StoreUrl { get; set; } = string.Empty;

        [Display(Name = "No. HP Toko (opsional)")]
        [RegularExpression(@"^(08|\+628)\d{8,11}$", ErrorMessage = "Format nomor HP Indonesia tidak valid (cth: 08123... atau +628123...).")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Deskripsi wajib diisi.")]
        [StringLength(2000, MinimumLength = 30, ErrorMessage = "Deskripsi harus 30-2000 karakter.")]
        [Display(Name = "Deskripsi / Detail Profil")]
        public string SellerDesc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Alamat Lengkap wajib diisi.")]
        [MinLength(10, ErrorMessage = "Alamat Lengkap minimal 10 karakter.")]
        [Display(Name = "Alamat Lengkap")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Saya menyetujui ketentuan.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "Anda harus menyetujui ketentuan untuk mendaftar.")]
        public bool IsAgreed { get; set; }
    }
}