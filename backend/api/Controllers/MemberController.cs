
namespace api.Controllers;

// [Authorize]
public class MemberController(IMemberRepository memberRepository) : BaseApiController
{
    [HttpGet("get-all")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetAll([FromQuery] PaginationParams paginationParams, CancellationToken cancellationToken)
    {
        PagedList<AppUser> pagedAppUsers = await memberRepository.GetAllTecAsync(paginationParams, cancellationToken);

        if (pagedAppUsers.Count == 0)
            return NoContent();

        PaginationHeader paginationHeader = new(
            CurrentPage: pagedAppUsers.CurrentPage,
            ItemsPerPage: pagedAppUsers.PageSize,
            TotalItems: pagedAppUsers.TotalItems,
            TotalPages: pagedAppUsers.TotalPages
        );

        Response.AddPaginationHeader(paginationHeader);

        List<MemberDto> memberDtos = [];

        foreach (AppUser user in pagedAppUsers)
        {
            MemberDto memberDto = Mappers.AppUserToMemberDto(user);

            memberDtos.Add(memberDto);
        }

        return memberDtos;
    }

    [HttpGet("get-by-username/{userName}")]
    public async Task<ActionResult<MemberDto>> GetByUserName(string userName, CancellationToken cancellationToken)
    {
        MemberDto user = await memberRepository.GetByUserNameAsync(userName, cancellationToken);

        if (user is null)
            return BadRequest("User Not Found");

        return user;
    }
}