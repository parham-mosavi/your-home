namespace api.Interfaces;

public interface ITokenService
{
    public Task<string> CreateTokenAsync(Models.AppUser appUser);
}