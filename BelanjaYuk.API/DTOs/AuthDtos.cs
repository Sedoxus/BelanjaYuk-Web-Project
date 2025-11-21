namespace BelanjaYuk.API.DTOs
{

    public record RegisterDto(
        string Username,
        string Email,
        string PhoneNumber,
        string Firstname,
        string Password,
        DateTime DOB,
        string IdGender
    );

    public record LoginDto(
        string EmailOrPhone,
        string Password
    );

    public record UserDto(
        string IdUser,
        string Username,
        string Email,
        string Firstname
    );

    public record LoginResponseDto(
        string Token, 
        UserDto User
    );
}