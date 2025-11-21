namespace BelanjaYuk.API.DTOs
{ 
    public record CategoryDto(
        string IdCategory, 
        string CategoryName
    );
    public record PaymentMethodDto(
        string IdPayment, 
        string PaymentName
    );
}