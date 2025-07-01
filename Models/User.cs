using Microsoft.AspNetCore.Identity; // For PasswordHasher
using MyBackendApi.Data;

namespace MyBackendApi.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ?Password { get; set; } 
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "user";
}

public static class DataSeeder
{
    public static void SeedUsers(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var passwordHasher = new PasswordHasher<User>();

            var adminUser = new User
            {
                Username = "imaya",
                Email = "imaya@gmail.com",
                Role = "admin"
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "imaya123");

            var normalUser1 = new User
            {
                Username = "kavi",
                Email = "kavi@gmail.com",
                Role = "user"
            };
            normalUser1.PasswordHash = passwordHasher.HashPassword(normalUser1, "kavi123");

            var normalUser2 = new User
            {
                Username = "chamo",
                Email = "chamo@gmail.com",
                Role = "user"
            };
            normalUser2.PasswordHash = passwordHasher.HashPassword(normalUser2, "chamo123");

            context.Users.AddRange(adminUser, normalUser1, normalUser2);
            context.SaveChanges();
        }
    }
}