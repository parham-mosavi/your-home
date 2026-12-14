using api.Enums;

namespace api.DTOs;

public record AddBuildingDto(
    string BuildingName,
    string City,
    string Country,
    string Address,
    string PostCode,
    string Plaque,
    int Floors,
    int AllUnit
);