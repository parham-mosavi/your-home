namespace api.Interfaces;

public interface IBuildingRepository
{
    public Task<Building?> AddBuildingAsync(
        Building userBuilding,
        ObjectId managerId,
        CancellationToken cancellationToken);
}