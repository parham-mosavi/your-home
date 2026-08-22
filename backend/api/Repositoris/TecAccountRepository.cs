namespace api.Repositoris;

public class TecAccountRepository : ITecAccountRepository
{

    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;
    // constructor - dependency injections
    public TecAccountRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("technician");
        _tokenService = tokenService;
    }

    #endregion


    public async Task<LoggedInDto?> RegisterAsync(RegisterDTO technician, CancellationToken cancellationToken)
    {
        AppUser user = await _collection.Find(doc => doc.PhoneNumber == technician.PhoneNumber)
            .FirstOrDefaultAsync(cancellationToken);

        if (user is not null)
        {
            return null;
        }

        AppUser appUser =
        Mappers.RegisterToAppUser(technician);

        await _collection.InsertOneAsync(appUser, null, cancellationToken);

        string token = _tokenService.CreateToken(appUser);

        LoggedInDto loggedInDto =
        Mappers.AppUserToLoggedinDto(appUser, token);

        return loggedInDto;
    }

    public async Task<LoggedInDto?> LoginAsync(LoginDto loginTecDto, CancellationToken cancellationToken)
    {
        AppUser user = await _collection.Find(doc
        => doc.PhoneNumber == loginTecDto.PhoneNumber).FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        string token = _tokenService.CreateToken(user);

        LoggedInDto loggedInTecDto =
            Mappers.AppUserToLoggedinDto(user, token);

        return loggedInTecDto;
    }
}
