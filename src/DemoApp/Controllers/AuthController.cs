using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DemoApp.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace DemoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IConfiguration config, ILogger<AuthController> logger)
    {
        _config = config;
        _logger = logger;
    }

    /// <summary>
    /// Loguje użytkownika i zwraca token JWT.
    /// </summary>
    /// <response code="200">Zwraca wygenerowany token JWT</response>
    /// <response code="400">Brak loginu lub hasła</response>
    /// <response code="401">Błędny login lub hasło</response>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            throw new BadRequestException("Nazwa użytkownika i hasło są wymagane.", "MISSING_CREDENTIALS");

        if (request.Username == "admin" && request.Password == "admin123")
        {
            _logger.LogInformation("Pomyślne logowanie użytkownika {Username} z rolą {Role}", request.Username, "Admin");
            return Ok(new LoginResponse(GenerateToken("admin", "Admin", "IT")));
        }

        if (request.Username == "user" && request.Password == "user123")
        {
            _logger.LogInformation("Pomyślne logowanie użytkownika {Username} z rolą {Role}", request.Username, "User");
            return Ok(new LoginResponse(GenerateToken("user", "User", "Sales")));
        }

        _logger.LogWarning("Nieudana próba logowania dla użytkownika {Username}", request.Username);
        return Unauthorized("Nieprawidłowe dane logowania");
    }

    private string GenerateToken(string username, string role, string department)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim("Department", department)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record LoginRequest(string Username, string Password);
public record LoginResponse(string Token);
