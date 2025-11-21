using System.Collections.Generic;

namespace BelanjaYuk.API.DTOs
{
   
    public record CheckoutDto(
        string IdPayment
    );

    public record RatingDto(
        int Rating, 
        string? Comment
    );


    public record TransactionDetailDto(
        string IdBuyerTransactionDetail,
        string IdProduct,
        string ProductName,
        int Qty,
        decimal PriceProduct,
        decimal DiscountProduct,
        int? Rating,
        string? RatingComment
    );

    public record TransactionDto(
        string IdBuyerTransaction,
        DateTime Datein,
        decimal FinalPrice,
        string PaymentName,
        List<TransactionDetailDto> TransactionDetails
    );
}