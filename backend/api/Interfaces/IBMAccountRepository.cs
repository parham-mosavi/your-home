using Microsoft.AspNetCore.SignalR.Protocol;

namespace api.Interfaces;

public interface IBMAccountRepository
{
    public Task<LoggedInDto?> RegisterAsync(RegisterDTO registerDTO, CancellationToken cancellationToken);

    public Task<LoggedInDto?> LoginAsync(LoginDto logintecdto, CancellationToken cancellationToken);

    public Task<LoggedInDto?> ReloadLoggedInUserAsync(string userId, string token, CancellationToken cancellationToken);

    public Task<UpdateResult?> UpdateLastActive(string userId, CancellationToken cancellationToken);
}
