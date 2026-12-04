using LabWork13.Contexts;
using LabWork13.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Drawing;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var jwtOptionsSection = builder.Configuration.GetRequiredSection("Jwt");

var issuer = jwtOptionsSection["Issuer"];
var audience = jwtOptionsSection["Audience"];
var keyStr = jwtOptionsSection["Key"];
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) //CookieAuthenticationDefaults
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
        };
    });


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/token/{userName}/{userRole}", (string userName, string userRole) =>
{

    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
    var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

    //var key = Encoding.ASCII.GetBytes(jwtOptionsSection.Key);

    var tokenHandler = new JsonWebTokenHandler();
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userName),
            new Claim(ClaimTypes.Role, userRole),
        ]),

        Expires = DateTime.UtcNow.AddDays(15),
        Issuer = issuer,
        Audience = audience,
        SigningCredentials = credentials
    };
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return Results.Ok(token);
});

app.MapGet("/create", async ([AsParameters] CreateUserDto createUser, AppDbContext context) =>
{
    //    var randomSalt = GenerateSalt();
    //    var passwordHash = HashPassword(createUser.Password, randomSalt);
    var passwordHash = HashPasswordByPasswordHasher(createUser);

    var user = new User
    {
        Id = Guid.NewGuid(),
        Name = createUser.Name,
        Login = createUser.Login,
        PasswordHash = passwordHash
    };

    try
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        return Results.Created($"/users/{user.Id}", user);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapGet("/hashes", async (AppDbContext context) =>
{
    var hashes = await context.Users
        .Select(u => u.PasswordHash )
        .ToListAsync();
    
    return Results.Ok(hashes);
});

app.MapGet("/user", (HttpContext context) =>
{
    return Results.Ok($"Привет, пользователь" +
        $"{context.User.Identity.Name}" +
        $"({context.User.FindFirst(ClaimTypes.Role).Value})!");
}).RequireAuthorization(p => p.RequireRole("User"));

app.MapGet("/admin", [Authorize(Roles = "Admin")] (HttpContext context) =>
{
    return Results.Ok($"Привет, админ" +
        $"{context.User.Identity.Name}" +
        $"({context.User.FindFirst(ClaimTypes.Role).Value})!");
}).RequireAuthorization(p => p.RequireRole("Admin"));

app.Run();

string HashPassword(string password, string salt)
{
    var passwordBytes = Encoding.UTF8.GetBytes(password + salt);
    var hashBytes = SHA256.HashData(passwordBytes);
    string passwordHash = Convert.ToHexString(hashBytes);
    return passwordHash;
}

string GenerateSalt()
    => Guid.NewGuid().ToString();

string HashPasswordByPasswordHasher(CreateUserDto createUserDto)
{
    var passwordHasher = new PasswordHasher<CreateUserDto>();
    return passwordHasher.HashPassword(createUserDto, createUserDto.Password);
}
