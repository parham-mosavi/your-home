
namespace api.Models;

[CollectionName("users")]
public class AppUser : MongoIdentityUser<ObjectId>
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
    // public string PhoneNumber { get; init; }
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PostCode { get; set; } = string.Empty;
    public string Plaque { get; init; } = string.Empty;
    public int? Floor { get; set; }
    public int? Unit { get; set; }
    public string Job { get; set; } = string.Empty;
    public DateTime LastActive { get; init; }
    public List<Photo> Photos { get; init; } = [];
}