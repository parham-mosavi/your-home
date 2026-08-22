
namespace api.DTOs;

public record LoginDto(
    string PhoneNumberOrUserName,
    string Password
);