namespace api.Interfaces;

public interface IBuildingRepository
{
    public Task<BuildingInfoDto> AddBuildingAsync(BuildingInfoDto userBuilding, ObjectId managerId, CancellationToken cancellationToken);
}