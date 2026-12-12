using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;

public class AccountController(IAccountRepository accountRepository) : BaseApiController
{
    [HttpPost("register-tec")]
    public async Task<ActionResult<LoggedInDto>> Register(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        if (registerDTO.Password != registerDTO.ConfirmPassword)
            return BadRequest("password do not match");

        LoggedInDto? loggedInDto = await accountRepository.RegisterTecAsync(registerDTO, cancellationToken);

        if (loggedInDto is null)
            return BadRequest("phoneNumber is alredy token");

        if (loggedInDto.Errors.Any())
            return BadRequest(loggedInDto.Errors);

        return loggedInDto;
    }

    [HttpPost("register-user")]
    public async Task<ActionResult<LoggedInDto>> RegisterUser(RegisterDTO registerDTO, CancellationToken cancellationToken)
    {
        if (registerDTO.Password != registerDTO.ConfirmPassword)
            return BadRequest("password do not match");

        LoggedInDto? user = await accountRepository.RegisterUserAsync(registerDTO, cancellationToken);

        if (user is null)
            return BadRequest("phoneNumber is alredy token");

        if (user.Errors.Any())
            return BadRequest(user.Errors);

        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoggedInDto>> Login(LoginDto logintecdto, CancellationToken cancellationToken)
    {
        LoggedInDto? user = await accountRepository.LoginAsync(logintecdto, cancellationToken);

        if (user.IsWrongCreds)
            return Unauthorized("Email or Password is wrong");

        return user;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<LoggedInDto>> ReloadLoggedInUser(CancellationToken cancellationToken)
    {
        string? token = null;

        bool isTokenValid = HttpContext.Request.Headers.TryGetValue
            ("Authorization", out var authHeader);

        if (isTokenValid)
            token = authHeader.ToString().Split(' ').Last();

        Console.WriteLine(token);

        if (string.IsNullOrEmpty(token))
            return Unauthorized("Token is expired or invalid. Login again.");

        string? userId = User.GetUserId();

        if (userId is null)
            return Unauthorized("Token is expired or invalid. Login again.2");

        LoggedInDto? loggedInManeger =
        await accountRepository.ReloadLoggedInUserAsync(userId, token, cancellationToken);

        if (loggedInManeger is null) return Unauthorized("user is logged out");

        return loggedInManeger;
    }
}