namespace api.Interfaces;

public interface ITecUserRepository
{
    public Task<DTOs.UpdateDto?> Update(string userId, Models.AppUser technician, CancellationToken cancellationToken);

}