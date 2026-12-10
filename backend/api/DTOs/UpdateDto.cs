namespace api.DTOs;

public record UpdateDto(
    string UserName,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string AboutMe,
    [MaxLength(20)] string City,
    [MaxLength(20)] string Country,
    // [MaxLength(100)] string Address,
    // [MaxLength(10)] string PostCode,
    // [MaxLength(20)] string Plaque,
    // int Floor,
    // int Unit,
    [MaxLength(20)] string? Job = null
);