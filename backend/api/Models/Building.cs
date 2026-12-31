namespace api.Models;

public class Building
{
    public ObjectId Id { get; init; }
    public string BuildingName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string PostCode { get; init; } = string.Empty;
    public string Plaque { get; init; } = string.Empty;
    public int Floors { get; init; }
    public int AllUnit { get; init; }
    public List<Unit> Units { get; init; } = [];
    public List<ObjectId> Managers { get; init; } = [];
}

public record Unit(
    string? PhoneNumber,
    int UnitNumber,
    int Debt,
    ObjectId? ResidentId,
    int ResidentCount
);