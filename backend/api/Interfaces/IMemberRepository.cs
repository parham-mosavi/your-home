namespace api.Interfaces;

public interface IMemberRepository
{
    public Task<PagedList<AppUser>> GetAllTecAsync(PaginationParams paginationParams, CancellationToken cancellationToken);
}
