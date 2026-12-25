namespace api.DTOs;

public record UnitDto(
    int UnitNumber,
    string PhoneNumber,
    int Debt,
    int ResidentCount
);