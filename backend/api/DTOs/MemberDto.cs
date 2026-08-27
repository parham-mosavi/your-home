namespace api.DTOs;

public record MemberDto(
    string UserName,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string City,
    string Country,
    string Address,
    string PostCode,
    int? Floor,
    int? Unit,
    string Job,
    DateTime LastActive,
    List<Photo> Photos
);