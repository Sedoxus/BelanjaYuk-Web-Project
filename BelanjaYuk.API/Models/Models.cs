using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BelanjaYuk.API.Models
{

    public class LtCategory
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdCategory { get; set; } = null!;

        [StringLength(100)]
        public string? CategoryName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        public virtual ICollection<MsProduct> Products { get; set; } = new List<MsProduct>();
    }

    public class LtGender
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdGender { get; set; } = null!;

        [StringLength(50)]
        public string? GenderName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        public virtual ICollection<MsUser> Users { get; set; } = new List<MsUser>();
    }

    public class LtPayment
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdPayment { get; set; } = null!;

        [StringLength(100)]
        public string? PaymentName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        public virtual ICollection<TrBuyerTransaction> BuyerTransactions { get; set; } = new List<TrBuyerTransaction>();
    }

    public class MsUser
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdUser { get; set; } = null!;

        [StringLength(100)]
        public string? UserName { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(200)]
        public string? LastName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DOB { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }

        [StringLength(36)]
        public string? IdGender { get; set; }

        [ForeignKey("IdGender")]
        public virtual LtGender? Gender { get; set; }
        public virtual MsUserPassword? UserPassword { get; set; }
        public virtual MsUserSeller? UserSeller { get; set; }
        public virtual ICollection<TrHomeAddress> HomeAddresses { get; set; } = new List<TrHomeAddress>();
        public virtual ICollection<TrBuyerCart> BuyerCarts { get; set; } = new List<TrBuyerCart>();
        public virtual ICollection<TrBuyerTransaction> BuyerTransactions { get; set; } = new List<TrBuyerTransaction>();
    }

    public class MsUserPassword
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdUserPassword { get; set; } = null!;

        [StringLength(36)]
        public string? IdUser { get; set; }

        [StringLength(200)]
        public string? PasswordHashed { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        [ForeignKey("IdUser")]
        public virtual MsUser? User { get; set; }
    }

    public class MsUserSeller
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdUserSeller { get; set; } = null!;

        [StringLength(36)]
        public string? IdUser { get; set; }

        [StringLength(100)]
        public string? StoreName { get; set; }

        [StringLength(1000)]
        public string? SellerDesc { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }

        [JsonIgnore]
        [ForeignKey("IdUser")]
        public virtual MsUser? User { get; set; }
        [JsonIgnore]
        public virtual ICollection<MsProduct> Products { get; set; } = new List<MsProduct>();
    }

    public class MsProduct
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdProduct { get; set; } = null!;

        [StringLength(36)]
        public string? IdUserSeller { get; set; }

        [StringLength(100)]
        public string? ProductName { get; set; }

        [StringLength(2000)]
        public string? ProductDesc { get; set; }

        public int? Stock { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Discount { get; set; }

        [StringLength(36)]
        public string? IdCategory { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }


        [ForeignKey("IdCategory")]
        public virtual LtCategory? Category { get; set; }

        [ForeignKey("IdUserSeller")]
        public virtual MsUserSeller? UserSeller { get; set; }
        public virtual ICollection<TrProductImages> ProductImages { get; set; } = new List<TrProductImages>();

        [JsonIgnore]
        public virtual ICollection<TrBuyerCart> BuyerCarts { get; set; } = new List<TrBuyerCart>();
        [JsonIgnore]
        public virtual ICollection<TrBuyerTransactionDetail> TransactionDetails { get; set; } = new List<TrBuyerTransactionDetail>();
    }

    public class TrHomeAddress
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdHomeAddress { get; set; } = null!;

        [StringLength(36)]
        public string? IdUser { get; set; }

        [StringLength(100)]
        public string? Provinsi { get; set; }

        [StringLength(100)]
        public string? KotaKabupaten { get; set; }

        [StringLength(100)]
        public string? Kecamatan { get; set; }

        [StringLength(20)]
        public string? KodePos { get; set; }

        [StringLength(2000)]
        public string? HomeAddressDesc { get; set; }

        public bool? IsPrimaryAddress { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        [ForeignKey("IdUser")]
        public virtual MsUser? User { get; set; }
    }

    public class TrBuyerCart
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdBuyerCart { get; set; } = null!;

        [StringLength(36)]
        public string? IdUser { get; set; }

        [StringLength(36)]
        public string? IdProduct { get; set; }

        public int? Qty { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        [ForeignKey("IdUser")]
        public virtual MsUser? User { get; set; }

        [ForeignKey("IdProduct")]
        public virtual MsProduct? Product { get; set; }
    }

    public class TrBuyerTransaction
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdBuyerTransaction { get; set; } = null!;

        [StringLength(36)]
        public string? IdUser { get; set; }

        [StringLength(36)]
        public string? IdPayment { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? FinalPrice { get; set; }

        public int? Rating { get; set; }

        [StringLength(1000)]
        public string? RatingComment { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }

        [ForeignKey("IdUser")]
        public virtual MsUser? User { get; set; }

        [ForeignKey("IdPayment")]
        public virtual LtPayment? Payment { get; set; }

        public virtual ICollection<TrBuyerTransactionDetail> TransactionDetails { get; set; } = new List<TrBuyerTransactionDetail>();
    }

    public class TrBuyerTransactionDetail
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdBuyerTransactionDetail { get; set; } = null!;

        [StringLength(36)]
        public string? IdBuyerTransaction { get; set; }

        [StringLength(36)]
        public string? IdProduct { get; set; }

        public int? Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PriceOfProduct { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountProduct { get; set; }

        public int? Rating { get; set; }

        [StringLength(1000)]
        public string? RatingComment { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }
        public bool? IsActive { get; set; }

        [JsonIgnore]
        [ForeignKey("IdBuyerTransaction")]
        public virtual TrBuyerTransaction? BuyerTransaction { get; set; }

        [ForeignKey("IdProduct")]
        public virtual MsProduct? Product { get; set; }
    }

    public class TrProductImages
    {
        [Key]
        [Required]
        [StringLength(36)]
        public string IdProductImages { get; set; } = null!;

        [StringLength(36)]
        public string? IdProduct { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string? ProductImage { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateUp { get; set; }

        [StringLength(36)]
        public string? UserIn { get; set; }

        [StringLength(36)]
        public string? UserUp { get; set; }

        public bool? IsActive { get; set; }
        [JsonIgnore]
        [ForeignKey("IdProduct")]
        public virtual MsProduct? Product { get; set; }
    }

    public class UpdateRatingRequest
    {
        [JsonPropertyName("idBuyerTransactionDetail")]
        public string IdBuyerTransactionDetail { get; set; } = string.Empty;

        [JsonPropertyName("idProduct")]
        public string IdProduct { get; set; } = string.Empty;

        [JsonPropertyName("rating")]
        public int Rating { get; set; }

        [JsonPropertyName("ratingComment")]
        public string? RatingComment { get; set; }
    }
}

