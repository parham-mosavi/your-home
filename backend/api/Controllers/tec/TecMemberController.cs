using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;

// [Authorize]
// public class TecMemberController(ITecMemberRepository tecMemberRepository) : BaseApiController
// {
//     [HttpGet("getall-tec")]
//     public async Task<ActionResult<List<LoggedInTecDto>>> GetAllTec(CancellationToken cancellationToken)
//     {
//         List<Technician>? users = await tecMemberRepository.GetAllTecAsync(cancellationToken);

//         if (users is null)
//         {
//             return NoContent();
//         }

//         List<LoggedInTecDto> loggedInTecDtos = [];

//         foreach (Technician user in users)
//         {
//             LoggedInTecDto loggedInTecDto =
//                 Mappers.TechnicianToLoggedInTecDto(user);

//             loggedInTecDtos.Add(loggedInTecDto);
//         }
//         return loggedInTecDtos;
//     }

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