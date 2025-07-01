using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace MyBackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private static readonly PasswordHasher<User> passwordHasher = new();

    // Seeded users with hashed passwords
    private static readonly List<User> Users = new()
    {
        CreateUser("admin", "123", "admin", "admin@example.com"),
        CreateUser("user", "123", "user", "user@example.com")
    };

    private static User CreateUser(string username, string password, string role, string email)
    {
        var user = new User
        {
            Username = username,
            Role = role,
            Email = email
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);
        return user;
    }

    [HttpPost("register")]
    public IActionResult Register(User newUser)
    {
        if (Users.Any(u => u.Username == newUser.Username))
            return BadRequest("Username already exists.");

        newUser.Role = "user";

        if (string.IsNullOrWhiteSpace(newUser.Password))
            return BadRequest("Password is required.");

        newUser.PasswordHash = passwordHasher.HashPassword(newUser, newUser.Password);
        newUser.Password = null;

        Users.Add(newUser);

        return Ok(new { message = "User registered successfully." });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest login)
    {
        var user = Users.FirstOrDefault(u => u.Username == login.Username);
        if (user == null)
            return Unauthorized("Invalid credentials");

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid credentials");

        var token = GenerateJwtToken(user);

        return Ok(new
        {
            username = user.Username,
            role = user.Role,
            token = token
        });
    }

    // Simple JWT token generator method (replace secret with secure config in production)
    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("SecureKeyOfTharushiImayaMathugama666"); // use config/env var
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature
            )
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

// User class definition
public class User
{
    public string Username { get; set; } = string.Empty;

    // Remove plaintext password, store only hash
    public string? Password { get; set; } // for registration only, will be null after hashing
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "user";
    public string Email { get; set; } = string.Empty;
}

// DTO for login request
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
