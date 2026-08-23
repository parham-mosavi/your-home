namespace api.Controllers;

public class TecUserController(ITecUserRepository tecUserRepository) : BaseApiController
{
    [HttpPut("updatebyid/{userId}")]
    public async Task<ActionResult<UpdateDto?>> Update(string userId, AppUser technician, CancellationToken cancellationToken)
    {
        UpdateDto? updateTecDto = await tecUserRepository.Update(userId, technician, cancellationToken);

        if (updateTecDto is null)
        {
            return NotFound("Operation failed");
        }

        return updateTecDto;
    }
}