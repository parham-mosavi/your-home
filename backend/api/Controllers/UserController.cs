
namespace api.Controllers;

[Authorize]
public class UserController(IUserRepository userRepository) : BaseApiController
{
    [HttpPut("update-by-id")]
    public async Task<ActionResult<Response>> UpdateById(UpdateDto userInput, CancellationToken cancellationToken)
    {
        string? userId = User.GetUserId();

        if (userId is null)
            return Unauthorized("Login again.");

        UpdateResult? result = await userRepository.UpdateByIdAsync(userId, userInput, cancellationToken);

        if (result is null)
            return BadRequest("Operation failed.");

        Response res = new Response(
            Message: "User has been updated successfully."
        );

        return Ok(res);
    }
}
