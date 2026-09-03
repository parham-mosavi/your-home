namespace api.Controllers;

public class AdminController(IAdminRepository _adminRepository) : BaseApiController
{
    [HttpGet("get-user-with-role")]
    public async Task<ActionResult<IEnumerable<UserWithRoleDto>>> UserWithRoles()
    {
        IEnumerable<UserWithRoleDto> users 
            = await _adminRepository.UserWithRolesAsync();

        return users.Any() ? Ok(users) : NoContent();
    }
}