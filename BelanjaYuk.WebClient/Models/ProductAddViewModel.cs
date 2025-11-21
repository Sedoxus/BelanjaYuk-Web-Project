using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.WebClient.Models
{
    public class ProductAddViewModel
    {
        [Required(ErrorMessage = "Nama Barang wajib diisi.")]
        [Display(Name = "Nama Barang")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nama Barang harus 3-100 karakter.")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori wajib dipilih.")]
        [Display(Name = "Kategori Barang")]
        public string IdCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi wajib diisi.")]
        [Display(Name = "Deskripsi Barang")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Deskripsi harus 10-2000 karakter.")]
        public string ProductDesc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Harga wajib diisi.")]
        [Display(Name = "Harga (IDR)")]
        [Range(1, double.MaxValue, ErrorMessage = "Harga harus lebih dari 0.")]
        public decimal Price { get; set; }

        [Display(Name = "Diskon (%)")]
        [Range(0, 99, ErrorMessage = "Diskon harus antara 0-99.")]
        public decimal DiscountPercentage { get; set; } = 0;

        [Required(ErrorMessage = "Stok wajib diisi.")]
        [Display(Name = "Stok")]
        [Range(0, int.MaxValue, ErrorMessage = "Stok tidak boleh negatif.")]
        public int Qty { get; set; }

        [Display(Name = "Foto Produk (Bisa lebih dari 1)")]
        public List<IFormFile>? Images { get; set; }
        public IEnumerable<SelectListItem> CategoryOptions { get; set; } = new List<SelectListItem>();
    
    }

}
