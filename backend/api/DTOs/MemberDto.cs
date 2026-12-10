namespace api.DTOs;

public record MemberDto(
    string UserName,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string City,
    string Country,
    string Job,
    string AboutMe,
    DateTime LastActive,
    List<Photo> Photos
);