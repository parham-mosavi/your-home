using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;

public class BMAccountController(IBMAccountRepository bMAccountRepository) : BaseApiController
{
    [HttpPost("register")]
    public async Task<ActionResult<LoggedInDto>> Register(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        if (registerDTO.Password != registerDTO.ConfirmPassword)
            return BadRequest("password do not match");

        LoggedInDto? user = await bMAccountRepository.RegisterAsync(registerDTO, cancellationToken);

        if(user is null)
        return BadRequest("phoneNumber is alredy token");

        if (user.Errors.Any())
            return BadRequest(user.Errors);

        return Ok(user);
    }
}