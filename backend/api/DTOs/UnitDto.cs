namespace api.DTOs;

public record UnitDto(
    string? UnitNumber,
    string PhoneNumber,
    int Debt,
    int ResidentCount
);