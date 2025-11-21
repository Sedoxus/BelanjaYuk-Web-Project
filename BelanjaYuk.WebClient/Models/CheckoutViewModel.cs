using System.Collections.Generic;

namespace BelanjaYuk.WebClient.Models
{
    public class CheckoutRequestDto
    {
        public string IdPayment { get; set; }
        public List<CheckoutItemDto> Items { get; set; }
    }

    public class CheckoutItemDto
    {
        public string IdCart { get; set; }
        public string IdProduct { get; set; }
        public int Qty { get; set; }
        public decimal FinalPrice { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal Discount { get; set; }
    }

    public class ApiTransactionRequest
    {
        public string IdUser { get; set; }
        public string IdPayment { get; set; }
        public decimal FinalPrice { get; set; }
        public bool IsActive { get; set; } = true;
        public List<ApiTransactionDetailRequest> TransactionDetails { get; set; } = new();
    }

    public class ApiTransactionDetailRequest
    {
        public string IdProduct { get; set; }
        public int Qty { get; set; }
        public decimal PriceProduct { get; set; }
        public decimal DiscountProduct { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class CheckoutViewModel
    {
        public string PaymentMethod { get; set; }
        public List<string> SelectedCartIds { get; set; } = new();
    }
}
