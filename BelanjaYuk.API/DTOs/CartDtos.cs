namespace BelanjaYuk.API.DTOs
{

    public record CartAddDto(string IdProduct, int Qty);

    public record CartUpdateDto(int Qty);

    public record CartItemDto(
        string IdBuyerCart,
        string IdProduct,
        string ProductName,
        decimal Price,          
        decimal DiscountProduct,
        int Qty                 
    );
}