
using MongoDB.Driver.Linq;

namespace api.Repositoris;

public class UserRepository : IUserRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;
    private readonly UserManager<AppUser> _userManager;
    private readonly IPhotoService _photoService;

    // constructor - dependency injections
    public UserRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<AppUser> userManager, IPhotoService photoService)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
        _photoService = photoService;
        _userManager = userManager;
    }
    #endregion

    public async Task<AppUser?> GetByIdAsync(string userId, CancellationToken cancellationToken)
    {
        AppUser? appUser = await _collection.Find(doc => doc.Id.ToString() == userId).FirstOrDefaultAsync(cancellationToken);

        return appUser is null ? null : appUser;
    }

    public async Task<UpdateResult?> UpdateByIdAsync(string userId, UpdateDto updateDto, CancellationToken cancellationToken)
    {
        UpdateDefinition<AppUser> update = Builders<AppUser>.Update
        .Set(appUser => appUser.City, updateDto.City.Trim())
        .Set(appUser => appUser.Country, updateDto.Country.Trim())
        .Set(appUser => appUser.Address, updateDto.Address.Trim())
        .Set(appUser => appUser.PostCode, updateDto.PostCode.Trim())
        .Set(appUser => appUser.Plaque, updateDto.Plaque.Trim())
        .Set(appUser => appUser.Floor, updateDto.Floor)
        .Set(appUser => appUser.Unit, updateDto.Unit)
        .Set(appUser => appUser.Job, updateDto.Job.Trim());

        UpdateResult result = await _collection.UpdateOneAsync(
            doc => doc.Id.ToString() == userId, update, null, cancellationToken);

        if (!result.IsModifiedCountAvailable)
            return null;

        return result;
    }

    public async Task<Photo?> UploadPhotoAsync(IFormFile file, string userId, CancellationToken cancellationToken)
    {
        Photo photo;

        AppUser? appUser = await GetByIdAsync(userId, cancellationToken);

        if (appUser is null)
            return null;

        string[]? imageUrls = await _photoService.AddPhotoToDiskAsync(file, userId);

        if (imageUrls is not null)
        {
            photo = appUser.Photos.Count == 0
              ? Mappers.ConvertPhotoUrlsToPhoto(imageUrls, true)
              : Mappers.ConvertPhotoUrlsToPhoto(imageUrls, false);

            appUser.Photos.Add(photo);


            UpdateDefinition<AppUser> updatedUser = Builders<AppUser>.Update
                .Set(doc => doc.Photos, appUser.Photos);

            UpdateResult result = await _collection.UpdateOneAsync(doc => doc.Id.ToString() == userId, updatedUser, null, cancellationToken);

            return result.ModifiedCount == 1 ? photo : null;
        }

        return null;
    }

    public async Task<UpdateResult?> SetMainPhotoAsync(string userId, string photoUrlIn, CancellationToken cancellationToken)
    {
        #region 
        FilterDefinition<AppUser>? filterOld = Builders<AppUser>.Filter
            .Where(appUser => appUser.Id.ToString() == userId && appUser.Photos.Any<Photo>(photo => photo.IsMain == true));

        UpdateDefinition<AppUser>? updateOld = Builders<AppUser>.Update
            .Set(appUser => appUser.Photos.FirstMatchingElement().IsMain, false);

        await _collection.UpdateOneAsync(filterOld, updateOld, null, cancellationToken);
        #endregion

        #region 
        FilterDefinition<AppUser> filterNew = Builders<AppUser>.Filter
            .Where(appUser => appUser.Id.ToString() == userId && appUser.Photos.Any<Photo>(photo => photo.Url_165 == photoUrlIn));

        UpdateDefinition<AppUser>? updateNew = Builders<AppUser>.Update
            .Set(appUser => appUser.Photos.FirstMatchingElement().IsMain, true);

        return await _collection.UpdateOneAsync(filterNew, updateNew, null, cancellationToken);
        #endregion
    }
}
