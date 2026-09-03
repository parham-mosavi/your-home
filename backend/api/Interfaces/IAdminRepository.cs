namespace api.Interfaces;

public interface IAdminRepository
{
    public Task<IEnumerable<UserWithRoleDto>> UserWithRolesAsync();
    public Task<DeleteResult> DeleteUserAsync(string targetUserName, CancellationToken cancellationToken);
    
}