namespace api.DTOs;

public record AddBuildingDto(
    string City,
    string Country,
    string Address,
    string PostCode,
    string Plaque,
    int Floors,
    int AllUnit
);