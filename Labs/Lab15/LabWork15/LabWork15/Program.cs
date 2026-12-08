using LabWork15;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel;
using System.Management;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=labwork15.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapGet("/", () =>
{
    return Results.Ok("Приветка");
});

app.MapGet("/create-key", async (AppDbContext context) =>
{
    var key = new KeyModel
    {
        KeyId = Guid.NewGuid(),
        Key = CodeGenerator.GenerateKey(),
        CreatedAt = DateTime.Now,
    };

    try
    {
        await context.Keys.AddAsync(key);
        await context.SaveChangesAsync();
    }
    catch
    {
        return Results.BadRequest();
    }

    return Results.Created($"/keys/{key.KeyId}", key);
});

app.MapGet("/keys/{id:Guid}", async (Guid id, AppDbContext context) =>
{
    var key = await context.Keys
        .AsNoTracking()
        .FirstOrDefaultAsync(k => k.KeyId == id);

    return key is not null
        ? Results.Ok(key)
        : Results.NotFound();
});

app.MapGet("/keys", async (AppDbContext context) =>
{
    var keys = await context.Keys
        .AsNoTracking()
        .ToListAsync();

    return keys is not null
        ? Results.Ok(keys)
        : Results.NotFound();
});

app.MapGet("/keys/{key}", async (string key, AppDbContext context) =>
{
    var existingKey = await context.Keys
        .AsNoTracking()
        .FirstOrDefaultAsync(k => k.Key == key);

    return existingKey is not null
        ? Results.Ok(existingKey)
        : Results.NotFound();
});

app.MapGet("/keys/{keyId}/{hardwareId}", async (Guid keyId, string hardwareId, AppDbContext context) =>
{
    var isAvailableKey = await context.Licenses
        .AsNoTracking()
        .AnyAsync(l => l.KeyId == keyId);

    if (isAvailableKey)
        return Results.BadRequest();

    var license = new LicenseModel
    {
        LicenseId = Guid.NewGuid(),
        KeyId = keyId,
        HardwareId = hardwareId,
        IssuedAt = DateTime.Now,
    };

    try
    {
        await context.Licenses.AddAsync(license);
        await context.SaveChangesAsync();
        return Results.Ok(license);
    }
    catch
    {
        return Results.BadRequest();
    }

});

app.MapGet("/licenses", async (AppDbContext context) =>
{
    var licenses = await context.Licenses
        .AsNoTracking()
        .ToListAsync();

    return licenses is not null
        ? Results.Ok(licenses)
        : Results.NotFound();
});

app.Run();
