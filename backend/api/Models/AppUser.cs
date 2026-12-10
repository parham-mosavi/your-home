namespace api.Models;

[CollectionName("users")]
public class AppUser : MongoIdentityUser<ObjectId>
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string AboutMe { get; set; } = string.Empty;
    // public string PhoneNumber { get; init; }
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string Job { get; set; } = string.Empty;
    public DateTime LastActive { get; init; }
    public List<Photo> Photos { get; init; } = [];
    public List<ObjectId> ManagedBuildingIds { get; set; } = [];
    public List<ObjectId> ResidentBuildingIds { get; set; } = [];
}