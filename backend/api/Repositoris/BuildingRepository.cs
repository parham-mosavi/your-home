using MongoDB.Driver.Linq;

namespace api.Repositoris;

public class BuildingRepository : IBuildingRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly IMongoCollection<Building> _buildings;
    private readonly IMongoCollection<AppUser> _users;
    private readonly ITokenService _tokenService;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUserRepository _userRepository;

    // constructor - dependency injections
    public BuildingRepository(IMongoClient client, IMyMongoDbSettings dbSettings,
    ITokenService tokenService, UserManager<AppUser> userManager, IUserRepository userRepository)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
        _userManager = userManager;
        _buildings = dbName.GetCollection<Building>("buildings");
        _users = dbName.GetCollection<AppUser>("users");
        _userRepository = userRepository;
    }
    #endregion

    public async Task<AddBuildingDto> AddBuildingAsync(AddBuildingDto userBuilding, ObjectId managerId, CancellationToken cancellationToken)
    {
        // 1. بررسی تکراری نبودن کد پستی
        var existingBuilding = await _buildings
            .Find(b => b.PostCode == userBuilding.PostCode)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingBuilding is not null)
            return null;

        // 2. بررسی تعداد واحدها
        if (userBuilding.AllUnit <= 0)
            throw new ArgumentException("AllUnit must be greater than zero");

        Building building = Mappers.ConvertAddBuildingDtoToBuilding(userBuilding, managerId);

        // // 3. ساخت واحدها
        // List<Unit> units = Enumerable
        //     .Range(1, userBuilding.AllUnit)
        //     .Select(i => new Unit(
        //         UnitNumber: i,
        //         Debt: 0,
        //         ResidentId: null,
        //         ResidentCount: 0
        //     ))
        //     .ToList();

        // // 4. ساخت ساختمان
        // Building building = new Building
        // {
        //     Id = ObjectId.GenerateNewId(),
        //     City = userBuilding.City,
        //     Country = userBuilding.Country,
        //     Address = userBuilding.Address,
        //     PostCode = userBuilding.PostCode,
        //     Plaque = userBuilding.Plaque,
        //     Floors = userBuilding.Floors,
        //     AllUnit = userBuilding.AllUnit,
        //     Units = units,
        //     Managers = [managerId]
        // };

        // 5. ذخیره ساختمان
        await _buildings.InsertOneAsync(building, null, cancellationToken);

        try
        {
            // 6. اضافه کردن آیدی ساختمان به لیست ساختمان‌های مدیریتی کاربر
            // FilterDefinition<AppUser> filter = Builders<AppUser>.Filter
            //     .Eq(doc => doc.Id, managerId);

            UpdateDefinition<AppUser> update = Builders<AppUser>.Update
                .AddToSet(u => u.ManagedBuildingIds, building.Id);

            UpdateResult result = await _users.UpdateOneAsync(doc => doc.Id == managerId, update,
             null, cancellationToken);

            if (result.MatchedCount == 0)
            {
                throw new Exception("Manager user not found");
            }

            AppUser? appUser = await _userManager.FindByIdAsync(managerId.ToString());

            if (appUser is null)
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
        }
        catch
        {
            // حذف ساختمان در صورت شکست به‌روزرسانی کاربر
            await _buildings.DeleteOneAsync(
                b => b.Id == building.Id,
                cancellationToken
            );

            throw;
        }
        return userBuilding;
    }

    public async Task<List<ShowBuildingDto>> GetAllBuildingsAsync(string userId, CancellationToken cancellationToken)
    {
        List<ShowBuildingDto> buildings = [];

        AppUser? appUser = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (appUser is null) return null;

        // Managed Buildings
        List<ObjectId> managedBuildingIds = await _users.AsQueryable()
        .Where(doc => doc.Id.ToString() == userId)
        .Select(doc => doc.ManagedBuildingIds)
        .FirstOrDefaultAsync(cancellationToken);

        if (managedBuildingIds is null || managedBuildingIds.Count == 0)  buildings.AddRange([]);
        
        else if (managedBuildingIds is not null){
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

        else if (residentBuildingIds is not null) {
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

    public async Task<ShowBuildingForManager?> GetBuildingForManagerByPostCodeAsync(string postCode, CancellationToken cancellationToken)
    {
        // پیدا کردن ساختمان با کد پستی
        Building? building = await _buildings
            .Find(b => b.PostCode == postCode)
            .FirstOrDefaultAsync(cancellationToken);

        // اگر ساختمانی پیدا نشد
        if (building is null)
            return null;

        // تبدیل Building به DTO
        ShowBuildingForManager result =
            Mappers.ConvertBuildingToShowBuildingForManager(building);

        return result;
    }

    public async Task<UnitDto?> AddResidentToUnitAsync(
        string postCode,
        ObjectId managerId,
        UnitDto dto,
        CancellationToken cancellationToken)
    {
        // 1. اعتبارسنجی اطلاعات
        if (!int.TryParse(dto.UnitNumber, out var unitNumber) ||
            unitNumber <= 0)
            return null;

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
            dto.Debt < 0 ||
            dto.ResidentCount <= 0)
            return null;

        // 2. پیدا کردن ساختمان و بررسی مدیر بودن
        var building = await _buildings
            .Find(b =>
                b.PostCode == postCode &&
                b.Managers.Contains(managerId))
            .FirstOrDefaultAsync(cancellationToken);

        if (building == null)
            return null;

        // 3. پیدا کردن واحد موردنظر
        var unit = building.Units
            .FirstOrDefault(u => u.UnitNumber == unitNumber);

        if (unit == null || unit.ResidentId != null)
            return null;

        // 4. پیدا کردن کاربر با شماره تلفن
        var resident = await _userManager
            .FindByNameAsync(dto.PhoneNumber);

        if (resident == null)
            return null;

        // 5. فیلتر ساختمان
        var filter = Builders<Building>.Filter.And(
            Builders<Building>.Filter.Eq(
                b => b.Id, building.Id),

            Builders<Building>.Filter.AnyEq(
                b => b.Managers, managerId)
        );

        // 6. آپدیت دقیق واحد با ArrayFilters
        var update = Builders<Building>.Update.Combine(
            Builders<Building>.Update.Set(
                "Units.$[unit].ResidentId", resident.Id),

            Builders<Building>.Update.Set(
                "Units.$[unit].Debt", dto.Debt),

            Builders<Building>.Update.Set(
                "Units.$[unit].ResidentCount", dto.ResidentCount)
        );

        var options = new UpdateOptions
        {
            ArrayFilters =
            [
                new BsonDocumentArrayFilterDefinition<BsonDocument>(
                    new BsonDocument
                    {
                        { "unit.UnitNumber", unitNumber },
                        { "unit.ResidentId", BsonNull.Value }
                    })
            ]
        };

        var result = await _buildings.UpdateOneAsync(
            filter,
            update,
            options,
            cancellationToken
        );

        // 7. بررسی نتیجه آپدیت
        if (result.ModifiedCount == 0)
            return null;

        // 8. اضافه کردن ساختمان به لیست ساختمان‌های محل سکونت
        var userUpdate = Builders<AppUser>.Update.AddToSet(
            u => u.ResidentBuildingIds,
            building.Id
        );

        await _users.UpdateOneAsync(
            u => u.Id == resident.Id,
            userUpdate,
            cancellationToken: cancellationToken
        );

        // 9. برگرداندن DTO
        return new UnitDto(
            unitNumber.ToString(),
            resident.PhoneNumber ?? dto.PhoneNumber,
            dto.Debt,
            dto.ResidentCount
        );
    }
}