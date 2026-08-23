using Microsoft.AspNetCore.SignalR.Protocol;

namespace api.Interfaces;

public interface IBMAccountRepository
{
    public Task<LoggedInDto?> RegisterAsync(RegisterDTO registerDTO, CancellationToken cancellationToken);

}
