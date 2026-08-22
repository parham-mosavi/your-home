namespace api.Repositoris;

public class BMUserRepository : IBMUserRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    // constructor - dependency injections
    private readonly ITokenService _tokenService;
    public BMUserRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("maneger");
        _tokenService = tokenService;
    }
    #endregion

    public async Task<UpdateResult?> UpdateByIdAsync(string userId, AppUser buildingManeger, CancellationToken cancellationToken)
    {
        UpdateDefinition<AppUser> updateDef = Builders<AppUser>.Update
        .Set(doc => doc.FirstName, buildingManeger.FirstName)
        .Set(doc => doc.LastName, buildingManeger.LastName)
        .Set(doc => doc.PhoneNumber, buildingManeger.PhoneNumber)
        .Set(doc => doc.City, buildingManeger.City)
        .Set(doc => doc.Country, buildingManeger.Country)
        .Set(doc => doc.Floor, buildingManeger.Floor)
        .Set(doc => doc.Unit, buildingManeger.Unit)
        .Set(doc => doc.Plaque, buildingManeger.Plaque)
        .Set(doc => doc.PostCode, buildingManeger.PostCode);

        UpdateResult? result = await _collection.UpdateOneAsync
        (user => user.Id.ToString() == userId, updateDef, null, cancellationToken);

        if (!result.IsModifiedCountAvailable) return null;

        return result;
    }
}
