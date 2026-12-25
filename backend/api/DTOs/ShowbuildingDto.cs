using api.Enums;

namespace api.DTOs;

public record ShowBuildingDto(
    string Id,
    string BuildingName,
    string City,
    string Country,
    string Address,
    string PostCode,
    string Plaque,
    int Floors,
    int AllUnit,
    AccessMode AccessMode
);