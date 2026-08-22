namespace api.Repositoris;

public class BMAccountRepository : IBMAccountRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    // constructor - dependency injections
    private readonly ITokenService _tokenService;
    public BMAccountRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
    }
    #endregion
    public async Task<LoggedInDto?> RegisterAsync(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        AppUser user = await _collection.Find(doc =>
            doc.PhoneNumber == registerDTO.PhoneNumber).FirstOrDefaultAsync(cancellationToken);

        if(user is not null)
            return null;

        

        AppUser buildingManeger =
            Mappers.RegisterToAppUser(registerDTO);

        await _collection.InsertOneAsync(buildingManeger, null, cancellationToken);

        string token = _tokenService.CreateToken(buildingManeger);

        LoggedInDto loggedInManeger =
            Mappers.AppUserToLoggedinDto(buildingManeger, token);

        return loggedInManeger;

    }

    public async Task<LoggedInDto?> LoginAsync(LoginDto logintecdto, CancellationToken cancellationToken)
    {
        AppUser user = await _collection.Find(doc => doc.PhoneNumber == logintecdto.PhoneNumber).FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        string token = _tokenService.CreateToken(user);

        LoggedInDto loggedInManeger =
            Mappers.AppUserToLoggedinDto(user, token);

        return loggedInManeger;
    }

    public async Task<LoggedInDto?> ReloadLoggedInUserAsync(string userId, string token, CancellationToken cancellationToken)
    {
        AppUser user =
        await _collection.Find(doc => doc.Id.ToString() == userId).FirstOrDefaultAsync(cancellationToken);

        if (user is null) return null;

        return Mappers.AppUserToLoggedinDto(user, token);
    }
}