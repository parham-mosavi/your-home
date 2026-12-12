namespace api.Interfaces;

public interface IBuildingRepository
{
    public Task<BuildingDto> AddBuildingAsync(BuildingDto userBuilding, ObjectId managerId, CancellationToken cancellationToken);
}