namespace api.Controllers;

public class TecAccountController(ITecAccountRepository tecAccountRepository) : BaseApiController
{
    [HttpPost("register-tec")]
    public async Task<ActionResult<LoggedInDto>> Register(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        if (registerDTO.Password != registerDTO.ConfirmPassword)
        {
            return BadRequest("password do not match");
        }

        LoggedInDto? loggedInTecDto = await tecAccountRepository.RegisterAsync(registerDTO, cancellationToken);

        if (loggedInTecDto is null)
        {
            return BadRequest("PhoneNumber is not true");
        }

        return loggedInTecDto;
    }

    [HttpPost("login-tec")]
    public async Task<ActionResult<LoggedInDto>> Login(LoginDto loginTecDto, CancellationToken cancellationToken)
    {
        LoggedInDto? loggedInTecDto = await tecAccountRepository.LoginAsync(loginTecDto, cancellationToken);

        if (loggedInTecDto is null)
        {
            return BadRequest("password or phoneNumber is do not mathe");
        }

        return loggedInTecDto;
    }
}