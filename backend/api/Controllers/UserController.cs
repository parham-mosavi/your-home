
using api.Extensions.Validations;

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

    [HttpPost("add-photo")]
    public async Task<ActionResult<Photo>> AddPhoto([AllowedFileExtensions]
        IFormFile file, CancellationToken cancellationToken)
    {
        if(file is null) return BadRequest("No file selected with this request");

        string? userId = User.GetUserId();

        if(userId is null) return Unauthorized("You are not logged in. please login again");

        Photo? photo = await userRepository.UploadPhotoAsync(file ,userId, cancellationToken);

        return photo is null ? BadRequest("Add photo failed. See logger") : photo;
    }
}
