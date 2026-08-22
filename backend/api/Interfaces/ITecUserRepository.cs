namespace api.Interfaces;

public interface ITecUserRepository
{
    public Task<UpdateTecDto?> Update(string userId, AppUser technician, CancellationToken cancellationToken);

}