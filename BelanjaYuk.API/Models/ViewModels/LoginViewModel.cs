using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.API.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email atau nomor HP wajib diisi.")]
        [StringLength(100, ErrorMessage = "Email atau nomor HP tidak boleh lebih dari 100 karakter.")]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kata sandi wajib diisi.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Kata sandi minimal 8 karakter.")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = false;
    }
}