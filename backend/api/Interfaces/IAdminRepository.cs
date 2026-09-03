namespace api.Interfaces;

public interface IAdminRepository
{
    public Task<IEnumerable<UserWithRoleDto>> UserWithRolesAsync();
}