namespace BelanjaYuk.API.DTOs
{
    public record SellerRegisterDto(
        string SellerName,
        string SellerDesc,
        string Address,
        string PhoneNumber
    );

    public record SellerDto(
        string IdUserSeller,
        string SellerName,
        string SellerDesc,
        string Address,
        string PhoneNumber,
        string SellerCode
    );
}