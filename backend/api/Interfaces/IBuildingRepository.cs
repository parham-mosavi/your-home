namespace api.Interfaces;

public interface IBuildingRepository
{
    public Task<AddBuildingDto?> AddBuildingAsync(AddBuildingDto userBuilding, ObjectId managerId, CancellationToken cancellationToken);
    public Task<ShowBuildingForManager?> GetBuildingForManagerByPostCodeAsync(string userId , string postCode, CancellationToken cancellationToken);
    public Task<UpdateResult?> AddResidentToUnitAsync(ObjectId managerId, string postCode, UnitDto unitDto, CancellationToken cancellationToken);
    public Task<List<ShowBuildingDto>?> GetAllBuildingsAsync(string userId, CancellationToken cancellationToken);
}