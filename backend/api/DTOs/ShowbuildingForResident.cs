namespace api.DTOs;

public record ShowbuildingForResident
(
    string? PhoneNumber,
    int UnitNumber,
    int Debt,
    int ResidentCount
);