namespace api.Repositoris;

public class MemberRepository : IMemberRepository
{
    #region dependency injections
    private readonly IMongoCollection<Models.AppUser> _collection;
    // constructor - dependency injections
    public MemberRepository(IMongoClient client, IMyMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Models.AppUser>("users");
    }
    #endregion

    public async Task<PagedList<AppUser>> GetAllTecAsync(PaginationParams paginationParams, CancellationToken cancellationToken)
    {
        IQueryable<AppUser> query = _collection.AsQueryable();

        query = query.Where(doc => doc.Roles.Contains(ObjectId.Parse("6b368d1eed6db43b8086ec6e")));

        PagedList<AppUser> user = await PagedList<AppUser>.CreatePagedListAsync(
            query, paginationParams.PageNumber, paginationParams.PageSize, cancellationToken);

        return user;
    }

    public async Task<MemberDto> GetByUserNameAsync(string userName, CancellationToken cancellationToken)
    {
        AppUser appUser = await _collection.Find(doc => doc.UserName == userName).FirstOrDefaultAsync(cancellationToken);

        if (appUser is null)
        return null;

        MemberDto memberDto = Mappers.AppUserToMemberDto(appUser);

        return memberDto;
    }
}
