using MongoDB.Driver.Linq;

namespace api.Repositoris;

public class BuildingRepository : IBuildingRepository
{
    #region dependency injections
    private readonly IMongoClient _client;
    private readonly IMongoCollection<Building> _buildings;
    private readonly IMongoCollection<AppUser> _users;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUserRepository _userRepository;

    public BuildingRepository(IMongoClient client,
     IMyMongoDbSettings dbSettings,
      UserManager<AppUser> userManager, IUserRepository userRepository)
    {
        _client = client;
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _users = dbName.GetCollection<AppUser>("users");
        _userManager = userManager;
        _buildings = dbName.GetCollection<Building>("buildings");
        _userRepository = userRepository;
    }
    #endregion

    public async Task<AddBuildingDto?> AddBuildingAsync(AddBuildingDto userBuilding, ObjectId managerId, CancellationToken cancellationToken)
    {
        AppUser? appUser = await _userManager.FindByIdAsync(managerId.ToString());

        if (appUser is null)
            throw new Exception("Manager user not found");

        bool isBuilding = await _buildings
        .Find(building => building.PostCode == userBuilding.PostCode)
        .AnyAsync(cancellationToken);

        if (isBuilding) return null;

        Building building = Mappers.ConvertAddBuildingDtoToBuilding(userBuilding, managerId);

        await _buildings.InsertOneAsync(building, null, cancellationToken);

        UpdateDefinition<AppUser> update = Builders<AppUser>.Update
            .AddToSet(u => u.ManagedBuildingIds, building.Id);

        UpdateResult result = await _users.UpdateOneAsync(doc => doc.Id == managerId, update,
         null, cancellationToken);

        if (result.MatchedCount == 0)
            throw new Exception("Manager user not found");

        bool isManager = await _userManager.IsInRoleAsync(appUser, "manager");

        if (!isManager)
        {
            var roleResult = await _userManager.AddToRoleAsync(appUser, "manager");

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    string.Join(", ", roleResult.Errors.Select(e => e.Description))
                );
            }
        }
        else
        {
            Console.WriteLine("role allredy manager");
        }

        return userBuilding;
    }

    public async Task<object?> GetBuildingForManagerOrResidentByPostCodeAsync(ObjectId userId, string postCode, CancellationToken cancellationToken)
    {
        bool isUser = await _users.Find(doc => doc.Id == userId).AnyAsync(cancellationToken);

        if (!isUser) return null;

        Building? building = await _buildings
            .Find(b => b.PostCode == postCode)
            .FirstOrDefaultAsync(cancellationToken);

        if (building is null)
            return null;

        bool isManager = building.Managers.Contains(userId);

        if (isManager)
        {
            ShowBuildingForManager units =
                Mappers.ConvertBuildingToShowBuildingForManager(building);
            return units;
        }

        Unit? unit = building.Units.FirstOrDefault(unit => unit.ResidentId == userId);

        if (unit is not null)
        {
            ShowbuildingForResident showUnit =
                Mappers.ConvertBuildingToShowBuildingForResident(unit);
            return showUnit;
        }

        Console.WriteLine("hello bug");
        return null;
    }

    public async Task<UpdateResult?> AddResidentToUnitAsync(ObjectId managerId, string postCode, UnitDto dto, CancellationToken cancellationToken)
    {
        bool isManager = await _buildings.AsQueryable()
        .Where(building => building.PostCode == postCode)
        .AnyAsync(building => building.Managers.Contains(managerId), cancellationToken);

        bool isUnit = await _buildings.AsQueryable()
        .Where(building => building.PostCode == postCode)
        .AnyAsync(building => building.Units
        .Any(unit => unit.UnitNumber == dto.UnitNumber && unit.ResidentId == null), cancellationToken);

        bool isUser = await _users
        .Find(doc => doc.PhoneNumber == dto.PhoneNumber)
        .AnyAsync(cancellationToken);

        if (!isManager || !isUnit || !isUser) return null;

        Building targetBuilding = await _buildings
        .Find(building => building.PostCode == postCode).FirstOrDefaultAsync();

        if (targetBuilding.AllUnit < dto.UnitNumber || dto.UnitNumber <= 0)
            return null;

        ObjectId? residentId = await GetUserIdByPhoneNumber(dto.PhoneNumber, cancellationToken);

        //set resident id in target unit in building
        UpdateDefinition<Building> update = Builders<Building>.Update
            .Set(building => building.Units.FirstMatchingElement().ResidentId, residentId)
            .Set(building => building.Units.FirstMatchingElement().PhoneNumber, dto.PhoneNumber)
            .Set(building => building.Units.FirstMatchingElement().Debt, dto.Debt)
            .Set(building => building.Units.FirstMatchingElement().ResidentCount, dto.ResidentCount);

        FilterDefinition<Building> filter = Builders<Building>.Filter
        .And(
            Builders<Building>.Filter.Eq(doc => doc.PostCode, postCode),
            Builders<Building>.Filter.ElemMatch(
                doc => doc.Units,
                unit => unit.UnitNumber == dto.UnitNumber
            )
        );

        UpdateResult update1 = await _buildings.UpdateOneAsync(filter, update, null, cancellationToken);

        //set building id in app user
        UpdateDefinition<AppUser> updateAppUser = Builders<AppUser>.Update
        .AddToSet(appUser => appUser.ResidentBuildingIds, targetBuilding.Id);

        return await _users.UpdateOneAsync(doc => doc.Id == residentId, updateAppUser, null, cancellationToken);
    }

    private async Task<ObjectId?> GetUserIdByPhoneNumber(string phoneNumber, CancellationToken cancellationToken)
    {
        AppUser user = await _users
        .Find(doc => doc.PhoneNumber == phoneNumber).FirstOrDefaultAsync(cancellationToken);

        return user.Id;
    }

    public async Task<List<ShowBuildingDto>?> GetAllBuildingsAsync(string userId, CancellationToken cancellationToken)
    {
        List<ShowBuildingDto> buildings = [];

        AppUser? appUser = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (appUser is null) return null;

        // Managed Buildings
        List<ObjectId> managedBuildingIds = await _users.AsQueryable()
        .Where(doc => doc.Id.ToString() == userId)
        .Select(doc => doc.ManagedBuildingIds)
        .FirstOrDefaultAsync(cancellationToken);

        if (managedBuildingIds is null || managedBuildingIds.Count == 0) buildings.AddRange([]);

        else if (managedBuildingIds is not null)
        {
            List<Building> managedBuildings = await _buildings.AsQueryable()
            .Where(building => managedBuildingIds.Contains(building.Id))
            .ToListAsync(cancellationToken);

            foreach (Building building in managedBuildings)
            {
                buildings.Add(Mappers.ConvertBuildingToShowBuildingDto(building, Enums.AccessMode.Managed));
            }
        }

        // Resident Buildings
        List<ObjectId> residentBuildingIds = await _users.AsQueryable()
        .Where(doc => doc.Id.ToString() == userId)
        .Select(doc => doc.ResidentBuildingIds)
        .FirstOrDefaultAsync(cancellationToken);

        if (residentBuildingIds is null || residentBuildingIds.Count == 0) buildings.AddRange([]);

        else if (residentBuildingIds is not null)
        {
            List<Building> residentBuildings = await _buildings.AsQueryable()
            .Where(building => residentBuildingIds.Contains(building.Id))
            .ToListAsync(cancellationToken);

            foreach (Building building in residentBuildings)
            {
                buildings.Add(Mappers.ConvertBuildingToShowBuildingDto(building, Enums.AccessMode.Resident));
            }
        }

        return buildings;
    }
}