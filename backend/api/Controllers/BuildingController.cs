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

    [HttpGet("manager/{postCode}")]
    public async Task<IActionResult> GetBuildingForManager(string postCode, CancellationToken cancellationToken)
    {
        var building = await buildingRepository
            .GetBuildingForManagerByPostCodeAsync(postCode, cancellationToken);

        if (building is null)
            return NotFound("Building not found.");

        return Ok(building);
    }

    [HttpPost("{postCode}/resident")]
    public async Task<IActionResult> AddResidentToUnit(
        string postCode,
        [FromBody] UnitDto unitDto,
        CancellationToken cancellationToken)
    {
        // 1. دریافت شناسه مدیر از JWT
        var managerClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!ObjectId.TryParse(managerClaim, out var managerId))
            return Unauthorized("شناسه کاربر معتبر نیست.");

        // 2. فراخوانی Repository
        var respons =
            await buildingRepository.AddResidentToUnitAsync(
                postCode,
                managerId,
                unitDto,
                cancellationToken
            );

        // 3. بررسی خطا
        if (respons is null)
            return BadRequest();

        // 4. برگرداندن DTO
        return Ok(respons);
    }
}