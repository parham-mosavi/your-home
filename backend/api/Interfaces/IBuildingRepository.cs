namespace api.Interfaces;

public interface IBuildingRepository
{
    public Task<AddBuildingDto> AddBuildingAsync(AddBuildingDto userBuilding, ObjectId managerId, CancellationToken cancellationToken);
    public Task<List<ShowBuildingDto>> GetAllBuildingsAsync(string userId, CancellationToken cancellationToken);
}