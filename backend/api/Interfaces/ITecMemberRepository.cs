namespace api.Interfaces;

public interface ITecMemberRepository
{
    public Task<PagedList<AppUser>> GetAllTecAsync(PaginationParams paginationParams ,CancellationToken cancellationToken);

    public Task<List<AppUser>> GetByTechniqueAsync(string Technique, CancellationToken cancellationToken);
}
