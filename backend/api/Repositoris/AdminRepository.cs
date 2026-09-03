namespace api.Repositoris;

public class AdminRepository : IAdminRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;
    private readonly UserManager<AppUser> _userManager;

    // constructor - dependency injections
    public AdminRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<AppUser> userManager)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
        _userManager = userManager;
    }
    #endregion

    public async Task<IEnumerable<UserWithRoleDto>> UserWithRolesAsync()
    {
        List<UserWithRoleDto> userWithRoles = [];

        IEnumerable<AppUser> appUsers = _userManager.Users;

        foreach (AppUser user in appUsers)
        {
            IEnumerable<string> roles = await _userManager.GetRolesAsync(user);

            userWithRoles.Add(
                new UserWithRoleDto(
                    UserName: user.UserName!,
                    PhoneNumber: user.PhoneNumber!,
                    ProfilePhotoUrl: user.Photos.FirstOrDefault(photo => photo.IsMain)?.Url_165,
                    Roles: roles
                )
            );
        }
        return userWithRoles;
    }
}
