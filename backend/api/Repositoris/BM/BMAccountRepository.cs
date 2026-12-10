using Microsoft.AspNetCore.Http.HttpResults;
using MongoDB.Driver.Linq;

namespace api.Repositoris;

public class BMAccountRepository : IBMAccountRepository
{
    #region dependency injections
    private readonly IMongoCollection<Models.AppUser> _collection;
    // constructor - dependency injections
    private readonly ITokenService _tokenService;
    private readonly UserManager<Models.AppUser> _userManager;
    public BMAccountRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<Models.AppUser> userManager)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Models.AppUser>("users");
        _tokenService = tokenService;
        _userManager = userManager;
    }
    #endregion
    public async Task<LoggedInDto?> RegisterAsync(RegisterDTO registerDTO, CancellationToken cancellationToken)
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

        IdentityResult roleResult = await _userManager.AddToRoleAsync(appUser, "maneger");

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