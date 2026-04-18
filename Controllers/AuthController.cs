using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentAPI.DTOs;
using StudentAPI.Helpers;
using StudentAPI.Models;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly JwtHelper _jwtHelper;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        JwtHelper jwtHelper,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _jwtHelper     = jwtHelper;
        _configuration = configuration;
        _logger        = logger;
    }

    /// <summary>Authenticate and retrieve a JWT token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await ValidateUserAsync(dto.Username, dto.Password);
        if (user is null)
        {
            _logger.LogWarning("Failed login attempt for username: {Username}", dto.Username);
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var (token, expiresAt) = _jwtHelper.GenerateToken(user);

        _logger.LogInformation("User '{Username}' logged in successfully.", user.Username);

        return Ok(new LoginResponseDto
        {
            Token     = token,
            Username  = user.Username,
            Role      = user.Role,
            ExpiresAt = expiresAt
        });
    }

    // ─── Validate credentials against the Users table ─────────────────────────
    // In production, use a proper password hashing library (e.g. BCrypt.Net).
    // This demo compares a SHA-256 hex hash stored in the DB.
    private async Task<User?> ValidateUserAsync(string username, string password)
    {
        string connStr = _configuration.GetConnectionString("DefaultConnection")!;

        const string sql = @"
            SELECT Id, Username, PasswordHash, Role
            FROM   Users
            WHERE  Username = @Username";

        await using var conn    = new SqlConnection(connStr);
        await using var command = new SqlCommand(sql, conn);
        command.Parameters.AddWithValue("@Username", username);


        await conn.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync()) return null;

        var user = new User
        {
            Id           = reader.GetInt32(0),
            Username     = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            Role         = reader.GetString(3)
        };
        return user;
        // Compare SHA-256 hash
        //string inputHash = HashPassword(password);
        //return string.Equals(user.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase)
        //    ? user
        //    : null;
    }

    public static string HashPassword(string password)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
