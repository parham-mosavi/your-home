namespace api.Controllers;

[Authorize]
public class BuildingController(IBuildingRepository buildingRepository) : BaseApiController
{
    [HttpPost("add-building")]
    public async Task<ActionResult<AddBuildingDto>> AddBuilding([FromBody] AddBuildingDto userBuilding, CancellationToken cancellationToken)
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

    [HttpGet("manager/{postCode}")]
    public async Task<IActionResult> GetBuildingForManager(string postCode, CancellationToken cancellationToken)
    {
        var building = await buildingRepository
            .GetBuildingForManagerByPostCodeAsync(postCode, cancellationToken);

        if (building is null)
            return NotFound("Building not found.");

        return Ok(building);
    }

    // [HttpPost("{postCode}/resident")]
    // public async Task<IActionResult> AddResidentToUnit(
    //     string postCode,
    //     [FromBody] UnitDto unitDto,
    //     CancellationToken cancellationToken)
    // {
    //     // 1. Get manager ID from JWT
    //     string? managerClaim = User.GetUserId();

    //     if (!ObjectId.TryParse(managerClaim, out ObjectId managerId))
    //         return Unauthorized("Invalid user ID.");

    //     // 2. Add resident
    //     UnitDto? response = await buildingRepository.AddResidentToUnitAsync(
    //         postCode,
    //         managerId,
    //         unitDto,
    //         cancellationToken);

    //     // 3. Check result
    //     if (response is null)
    //         return BadRequest("Adding resident failed.");

    //     // 4. Return result
    //     return Ok(response);
    // }

    [HttpPut("addresident/{postCode}")]
    public async Task<ActionResult> AddResidentToUnit(string postCode, UnitDto unitDto, CancellationToken cancellationToken)
    {
        string? userId = User.GetUserId();

        if (userId is null)
            return Unauthorized("plase login first");

        UpdateResult? result = await buildingRepository.AddResidentToUnitAsync(ObjectId.Parse(userId), postCode, unitDto, cancellationToken);

        if (result is null) return BadRequest();

        return Ok(result);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<IEnumerable<ShowBuildingDto>>> GetAllBuilding(CancellationToken cancellationToken)
    {
        string? userId = User.GetUserId();

        if (userId is null) return Unauthorized("You are not login. please login again.");

        List<ShowBuildingDto> buildings = await buildingRepository.GetAllBuildingsAsync(userId, cancellationToken);

        if (buildings is null) return Unauthorized("You are not login. please login again.");

        if (buildings.Count == 0) return NoContent();

        return Ok(buildings);
    }

}