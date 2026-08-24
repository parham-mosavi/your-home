
namespace api.Repositoris;

public class UserRepository : IUserRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;
    private readonly UserManager<AppUser> _userManager;

    // constructor - dependency injections
    public UserRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<AppUser> userManager)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
        _userManager = userManager;
    }
    #endregion

    public async Task<UpdateResult?> UpdateByIdAsync(string userId, UpdateDto updateDto, CancellationToken cancellationToken)
    {
        UpdateDefinition<AppUser> update = Builders<AppUser>.Update
        .Set(appUser => appUser.City, updateDto.City.Trim())
        .Set(appUser => appUser.Country, updateDto.Country.Trim())
        .Set(appUser => appUser.Address, updateDto.Address.Trim())
        .Set(appUser => appUser.PostCode, updateDto.PostCode.Trim())
        .Set(appUser => appUser.Plaque, updateDto.Plaque.Trim())
        .Set(appUser => appUser.Floor, updateDto.Floor)
        .Set(appUser => appUser.Unit, updateDto.Unit)
        .Set(appUser => appUser.Job, updateDto.Job.Trim());

        UpdateResult result = await _collection.UpdateOneAsync(
            doc => doc.Id.ToString() == userId, update, null, cancellationToken);

        if(!result.IsModifiedCountAvailable)
            return null;

        return result;
    }


    // public record UpdateDto(
    //     [MaxLength(20)] string City,
    //     [MaxLength(20)] string Country,
    //     [MaxLength(100)] string Address,
    //     [MaxLength(10)] string PostCode,
    //     [MaxLength(20)] string Plaque,
    //     int Floor,
    //     int Unit,
    //     [MaxLength(20)] string Job
    // );
}
