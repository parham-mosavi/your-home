namespace api.Interfaces;

public interface ITecMemberRepository
{
    public Task<List<AppUser>> GetAllTecAsync(CancellationToken cancellationToken);

    public Task<List<AppUser>> GetByTechniqueAsync(string Technique, CancellationToken cancellationToken);
}
