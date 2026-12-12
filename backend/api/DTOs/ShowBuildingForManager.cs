namespace api.DTOs;

public record ShowBuildingForManager(
    string BuildingName,
    string City,
    string Country,
    string Address,
    string PostCode,
    string Plaque,
    int Floors,
    int AllUnit,
    List<Unit> Units,
    List<ObjectId> Managers
);