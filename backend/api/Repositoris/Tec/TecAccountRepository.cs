namespace api.Repositoris;

public class TecAccountRepository : ITecAccountRepository
{

    #region dependency injections
    private readonly IMongoCollection<Models.AppUser> _collection;
    private readonly ITokenService _tokenService;
    private readonly UserManager<Models.AppUser> _userManager;
    // constructor - dependency injections
    public TecAccountRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<Models.AppUser> userManager)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Models.AppUser>("users");
        _tokenService = tokenService;
        _userManager = userManager;
    }

    #endregion

    //register tec
    public async Task<LoggedInDto?> RegisterAsync(RegisterDTO registerDTO, CancellationToken cancellationToken)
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
}
