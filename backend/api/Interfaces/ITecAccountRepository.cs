namespace api.Interfaces;

public interface ITecAccountRepository
{
    public Task<LoggedInDto?> RegisterAsync(RegisterDTO tecnocine, CancellationToken cancellationToken);

    public Task<LoggedInDto?> LoginAsync(LoginDto loginTecDto, CancellationToken cancellationToken);

}