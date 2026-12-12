namespace api.Repositoris;

public class AccountRepository : IAccountRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;
    private readonly UserManager<AppUser> _userManager;

    // constructor - dependency injections
    public AccountRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<AppUser> userManager)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
        _userManager = userManager;
    }
    #endregion

    public async Task<LoggedInDto?> RegisterTecAsync(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {

        Models.AppUser appUser = Mappers.RegisterToAppUser(registerDTO);

        var user = await _collection.Find(doc => doc.PhoneNumber == registerDTO.PhoneNumber).FirstOrDefaultAsync(cancellationToken);

        if (user is not null)
            return null;

        IdentityResult result = await _userManager.CreateAsync(appUser, registerDTO.Password);

        LoggedInDto loggedInDto = new LoggedInDto();

        if (!result.Succeeded)
        {
            loggedInDto.Errors = result.Errors
                .Select(error => error.Description)
                .ToList();

            return loggedInDto;
        }

        IdentityResult roleResult = await _userManager.AddToRoleAsync(appUser, "technician");

        if (!roleResult.Succeeded)
        {
            loggedInDto.Errors = roleResult.Errors
                .Select(e => e.Description)
                .ToList();

            return loggedInDto;
        }

        string token = await _tokenService.CreateTokenAsync(appUser);

        loggedInDto = Mappers.AppUserToLoggedinDto(appUser, token);

        return loggedInDto;
    }

    public async Task<LoggedInDto?> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken)
    {
        // AppUser appUser = await _collection.Find(doc => doc.PhoneNumber == logintecdto.PhoneNumber).FirstOrDefaultAsync(cancellationToken);

        // if (appUser is null)
        // {
        //     return null;
        // }

        // string token = await _tokenService.CreateTokenAsync(appUser);

        // LoggedInDto loggedInManeger =
        //     Mappers.AppUserToLoggedinDto(appUser, token);

        // return loggedInManeger;

        LoggedInDto loggedInDto = new LoggedInDto();

        AppUser appUser = await _collection.Find(
            doc => doc.PhoneNumber == loginDto.PhoneNumberOrUserName
            || doc.NormalizedUserName == loginDto.PhoneNumberOrUserName.ToUpperInvariant())
            .FirstOrDefaultAsync(cancellationToken);

        if (appUser is null)
        {
            loggedInDto.IsWrongCreds = true;

            return loggedInDto;
        }

        bool isPasswordCorrect = await _userManager.CheckPasswordAsync(appUser, loginDto.Password);

        if (!isPasswordCorrect)
        {
            loggedInDto.IsWrongCreds = true;

            return loggedInDto;
        }

        string token = await _tokenService.CreateTokenAsync(appUser);

        loggedInDto = Mappers.AppUserToLoggedinDto(appUser, token);

        return loggedInDto;
    }

    public async Task<LoggedInDto?> ReloadLoggedInUserAsync(string userId, string token, CancellationToken cancellationToken)
    {
        AppUser user =
        await _collection.Find(doc => doc.Id.ToString() == userId).FirstOrDefaultAsync(cancellationToken);

        if (user is null) return null;

        return Mappers.AppUserToLoggedinDto(user, token);
    }

    public async Task<UpdateResult?> UpdateLastActive(string userId, CancellationToken cancellationToken)
    {
        if (userId is null) return null;

        UpdateDefinition<AppUser> updateUserLastActive = Builders<AppUser>.Update
            .Set(appUser => appUser.LastActive, DateTime.UtcNow);

        return await _collection.UpdateOneAsync(doc => doc.Id.ToString() == userId, updateUserLastActive, null, cancellationToken);
    }

    public async Task<LoggedInDto?> RegisterUserAsync(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        AppUser appUser = Mappers.RegisterToAppUser(registerDTO);

        var user = await _collection.Find(doc => doc.PhoneNumber == registerDTO.PhoneNumber).FirstOrDefaultAsync(cancellationToken);

        if (user is not null)
            return null;

        IdentityResult result = await _userManager.CreateAsync(appUser, registerDTO.Password);

        LoggedInDto loggedInDto = new LoggedInDto();

        if (!result.Succeeded)
        {
            loggedInDto.Errors = result.Errors
                .Select(error => error.Description)
                .ToList();

            return loggedInDto;
        }

        IdentityResult roleResult = await _userManager.AddToRoleAsync(appUser, "user");

        if (!roleResult.Succeeded)
        {
            loggedInDto.Errors = roleResult.Errors
                .Select(e => e.Description)
                .ToList();

            return loggedInDto;
        }

        string token = await _tokenService.CreateTokenAsync(appUser);

        loggedInDto = Mappers.AppUserToLoggedinDto(appUser, token);

        return loggedInDto;
    }
}