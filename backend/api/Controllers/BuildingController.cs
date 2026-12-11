namespace api.Controllers;

[Authorize]
public class BuildingController(
    IBuildingRepository buildingRepository
) : BaseApiController
{
    [HttpPost("add-building")]
    public async Task<ActionResult<Building>> AddBuilding(
        [FromBody] Building userBuilding,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!ObjectId.TryParse(userId, out var managerId))
            return Unauthorized();

        var building = await buildingRepository.AddBuildingAsync(
            userBuilding,
            managerId,
            cancellationToken
        );

        if (building is null)
            return BadRequest("PostCode already exists");

        return Ok(building);
    }
}