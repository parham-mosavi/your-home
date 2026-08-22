namespace api.Interfaces;

public interface IBMUserRepository
{
        public Task<UpdateResult?> UpdateByIdAsync(string userId, AppUser buildingManeger, CancellationToken cancellationToken);
}