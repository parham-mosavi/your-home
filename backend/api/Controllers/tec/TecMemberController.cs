using api.Models.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;

[Authorize]
public class TecMemberController(ITecMemberRepository tecMemberRepository) : BaseApiController
{
    [HttpGet("getall-tec")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetAll([FromQuery]PaginationParams paginationParams, CancellationToken cancellationToken)
    {
        PagedList<AppUser> pagedAppUsers = await tecMemberRepository.GetAllTecAsync(paginationParams, cancellationToken);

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
}

//     [HttpGet("gat-by-tec")] //get by id
//     public async Task<ActionResult<List<LoggedInTecDto>>> GetByTechnique(string technique, CancellationToken cancellationToken)
//     {
//         List<Technician>? users = await tecMemberRepository
//             .GetByTechniqueAsync(technique, cancellationToken);

//         if (users is null)
//         {
//             return NoContent();
//         }

//          List<LoggedInTecDto> loggedInTecDtos = [];

//         foreach (Technician user in users)
//         {
//             LoggedInTecDto loggedInTecDto =
//                 Mappers.TechnicianToLoggedInTecDto(user);

//             loggedInTecDtos.Add(loggedInTecDto);
//         }
//         return loggedInTecDtos;
//     }
// }