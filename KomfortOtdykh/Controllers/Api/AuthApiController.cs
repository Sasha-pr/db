using KomfortOtdykh.Services;

namespace KomfortOtdykh.Controllers.Api;

[ApiController]
[Route("api/auth")]
[Tags("Вход")]
public class AuthApiController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthApiController(AuthService auth) => _auth = auth;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginInput input)
    {
        var user = await _auth.ValidateAsync(input.Login, input.Password);
        if (user is null)
            return Unauthorized(new { message = "Неверный логин или пароль." });

        return new LoginResponse(_auth.CreateToken(user), user.DisplayName, DateTimeOffset.UtcNow.AddHours(8));
    }
}
