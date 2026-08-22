namespace api.Repositoris;

public class TecMemberRepository : ITecMemberRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    // constructor - dependency injections
    public TecMemberRepository(IMongoClient client, IMyMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("technician");
    }

    #endregion

    public async Task<List<AppUser>> GetAllTecAsync(CancellationToken cancellationToken)
    {
        List<AppUser> user = await _collection.Find(new BsonDocument()).ToListAsync(cancellationToken);

        return user;
    }


    public async Task<List<AppUser>> GetByTechniqueAsync(string Technique, CancellationToken cancellationToken)
    {
        List<AppUser> technicians = await _collection
            .Find<AppUser>(doc => doc.Job == Technique).ToListAsync(cancellationToken);

        return technicians;
    }
}
// List<AppUser> appUsers = await _collection.Find(new BsonDocument()).ToListAsync(cancellationToken);

// return appUsers;