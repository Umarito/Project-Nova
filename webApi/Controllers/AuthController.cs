using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.EmailService;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwt;

    private readonly IEmailService _emailService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService jwt,
        IEmailService emailService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwt = jwt;
        _emailService = emailService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing is not null)
        {
            return BadRequest(new { errors = new[] { "A user with this email already exists." } });
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        var roleResult = await _userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            // Role assignment should not block successful registration.
        }

        var token = await _jwt.CreateTokenAsync(user);

        try
        {
            await _emailService.SendAsync(dto.Email, "Registering to App", "You have successfully registered to our application!");
        }
        catch
        {
            // Email transport failure should not break successful registration.
        }

        return Ok(new { token });
    }

   [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
var user = await _userManager.FindByEmailAsync(dto.Email);

    if (user == null)
        return Unauthorized("Invalid credentials");

    var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);

    if (!result.Succeeded)
        return Unauthorized("Invalid credentials");

    var token = await _jwt.CreateTokenAsync(user);

    return Ok(new
    {
        token
    });
    }
    
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
        => Ok(new { message = "JWT logout: delete token on client" });

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
        => Ok(new
        {
            name = User.Identity?.Name,
            claims = User.Claims.Select(c => new { c.Type, c.Value })
        });
}
