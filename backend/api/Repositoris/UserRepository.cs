using MongoDB.Driver.Linq;

namespace api.Repositoris;

public class UserRepository : IUserRepository
{
    #region dependency injections
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;
    private readonly UserManager<AppUser> _userManager;
    private readonly IPhotoService _photoService;
    private readonly ILogger<UserRepository> _logger;

    // constructor - dependency injections
    public UserRepository(IMongoClient client, IMyMongoDbSettings dbSettings, ITokenService tokenService, UserManager<AppUser> userManager, IPhotoService photoService, ILogger<UserRepository> logger)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
        _tokenService = tokenService;
        _photoService = photoService;
        _userManager = userManager;
        _logger = logger;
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
        .Set(appUser => appUser.UserName, updateDto.UserName.Trim())
        .Set(appuser => appuser.NormalizedUserName, updateDto.UserName.ToUpper())
        .Set(appUser => appUser.PhoneNumber, updateDto.PhoneNumber.Trim())
        .Set(appUser => appUser.FirstName, updateDto.FirstName.Trim())
        .Set(appUser => appUser.LastName, updateDto.LastName.Trim())
        .Set(appUser => appUser.City, updateDto.City.Trim())
        .Set(appUser => appUser.Country, updateDto.Country.Trim())
        .Set(appUser => appUser.AboutMe, updateDto.AboutMe.Trim())
        .Set(appUser => appUser.Job, updateDto.Job!.Trim());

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

    public async Task<UpdateResult?> DeletePhotoAsync(string userId, string urlIn, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(urlIn)) return null;

        Photo photo = await _collection.AsQueryable()
        .Where(doc => doc.Id.ToString() == userId)
        .SelectMany(doc => doc.Photos)
        .Where(photos => photos.Url_165 == urlIn)
        .FirstOrDefaultAsync(cancellationToken);

        if (photo is null) return null;

        if (photo.IsMain) return null;

        bool isDeleteSuccess = await _photoService.DeletePhotoFromDiskAsync(photo);

        if (!isDeleteSuccess)
        {
            _logger.LogError("Delete Photo form disk failed");

            return null;
        }

        UpdateDefinition<AppUser> updateDef = Builders<AppUser>.Update
            .PullFilter(doc => doc.Photos, photo => photo.Url_165 == urlIn);

        return await _collection.UpdateOneAsync(appUser => appUser.Id.ToString() == userId, updateDef, null, cancellationToken);
    }
}
