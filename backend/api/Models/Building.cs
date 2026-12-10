namespace api.Models;

public class Building 
{
    public ObjectId Id { get; set; }
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PostCode { get; set; } = string.Empty;
    public string Plaque { get; init; } = string.Empty;
    public int Floors{ get; set; }
    public int AllUnit { get; set; }
    public List<Unit> Units { get; set; } = [];
}

public record Unit(
    int UnitNumber,
    int Debt,
    ObjectId ResidentId,
    int ResidentCount
);