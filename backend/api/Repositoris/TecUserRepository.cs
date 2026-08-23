namespace api.Repositoris;

public class TecUserRepository : ITecUserRepository
{
    #region dependency injections
    private readonly IMongoCollection<Models.AppUser> _collection;
    // constructor - dependency injections
    public TecUserRepository(IMongoClient client, IMyMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Models.AppUser>("technician");
    }

    #endregion

    public async Task<DTOs.UpdateDto?> Update(string userId, Models.AppUser technician, CancellationToken cancellationToken)
    {
        Models.AppUser? user = await _collection.Find(doc => doc.Id.ToString() == userId).FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        UpdateDefinition<UpdateDto> updateDef = Builders<UpdateDto>.Update
            .Set(user => user.PhoneNumber, technician.PhoneNumber.Trim().ToLower())
            .Set(user => user.Job, technician.Job.Trim().ToLower())
            .Set(user => user.City, technician.City.Trim().ToLower())
            .Set(user => user.Country, technician.Country.Trim().ToLower());

        await _collection.UpdateOneAsync(user => user.Id.ToString() == userId, updateDef, null, cancellationToken);


        return null;
    }
}