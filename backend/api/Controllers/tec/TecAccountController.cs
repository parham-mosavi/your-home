namespace api.Controllers;

public class TecAccountController(ITecAccountRepository tecAccountRepository) : BaseApiController
{
    [HttpPost("register-tec")]
    public async Task<ActionResult<LoggedInDto>> Register(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        if (registerDTO.Password != registerDTO.ConfirmPassword)
            return BadRequest("password do not match");

        LoggedInDto? loggedInDto = await tecAccountRepository.RegisterAsync(registerDTO, cancellationToken);

        if (loggedInDto is null)
            return BadRequest("phoneNumber is alredy token");

        if (loggedInDto.Errors.Any())
        return BadRequest(loggedInDto.Errors);
        
        return loggedInDto;
    }
}

    // [HttpPost("register")]
    // public async Task<ActionResult<LoggedInDto>> Register(RegisterDTO registerDTO, CancellationToken cancellationToken)
    // {
    //     if (registerDTO.Password != registerDTO.ConfirmPassword)
    //         return BadRequest("password do not match");

    //     LoggedInDto? user = await bMAccountRepository.RegisterAsync(registerDTO, cancellationToken);

    //     if(user is null)
    //     return BadRequest("phoneNumber is allredy token");

    //     if (user.Errors.Any())
    //         return BadRequest(user.Errors);

    //     return Ok(user);
    // }