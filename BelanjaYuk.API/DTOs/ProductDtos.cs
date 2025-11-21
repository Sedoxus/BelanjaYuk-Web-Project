namespace BelanjaYuk.API.DTOs
{
  
    public record ProductCreateDto(
        string ProductName,
        string ProductDesc,
        string IdCategory,
        decimal Price,
        decimal DiscountProduct,
        int Qty
    );

    public record ProductUpdateDto(
        string ProductName,
        string ProductDesc,
        string IdCategory,
        decimal Price,
        decimal DiscountProduct,
        int Qty
    );

    public record ProductDto(
        string IdProduct,
        string ProductName,
        string ProductDesc,
        decimal Price,
        decimal DiscountProduct,
        int Qty,
        string CategoryName
    );
}