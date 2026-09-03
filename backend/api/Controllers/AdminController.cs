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

    [HttpDelete("delete-User/{targetUserName}")]
    public async Task<ActionResult<Response>> DeleteUser(string targetUserName, CancellationToken cancellationToken)
    {
        string? userId = User.GetUserId();

        if(userId is null) return Unauthorized();

        DeleteResult? result = await _adminRepository.DeleteUserAsync(targetUserName, cancellationToken);
    
        if(result is null) return BadRequest();

        return Ok(new Response(Message: "user deleted successfully"));
    }
}