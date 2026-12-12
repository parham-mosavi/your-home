namespace api.Interfaces;

public interface IAccountRepository
{
    public Task<LoggedInDto?> RegisterTecAsync(RegisterDTO tecnocine, CancellationToken cancellationToken);
    public Task<LoggedInDto?> RegisterUserAsync(RegisterDTO registerDTO, CancellationToken cancellationToken);
    public Task<LoggedInDto?> LoginAsync(LoginDto logintecdto, CancellationToken cancellationToken);

    public Task<LoggedInDto?> ReloadLoggedInUserAsync(string userId, string token, CancellationToken cancellationToken);

    public Task<UpdateResult?> UpdateLastActive(string userId, CancellationToken cancellationToken);

}
