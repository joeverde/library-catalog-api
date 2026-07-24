using System.ComponentModel.DataAnnotations;
using LibraryCatalog.Api.Data;
using LibraryCatalog.Api.Dtos;
using LibraryCatalog.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var items = app.MapGroup("/api/items");

items.MapGet("/", async (
    AppDbContext db,
    string? q,
    string? genre,
    string? mediaType,
    int page = 1,
    int pageSize = 10) =>
{
    if (page < 1)
    {
        return Results.BadRequest(new { error = "page must be at least 1." });
    }

    if (pageSize < 1 || pageSize > 100)
    {
        return Results.BadRequest(new { error = "pageSize must be between 1 and 100." });
    }

    if (!string.IsNullOrWhiteSpace(mediaType) &&
        mediaType is not ("Book" or "Movie"))
    {
        return Results.BadRequest(new { error = "mediaType must be 'Book' or 'Movie'." });
    }

    var query = db.CatalogItems.AsQueryable();

    if (!string.IsNullOrWhiteSpace(q))
    {
        var term = q.Trim();
        query = query.Where(i =>
            i.Title.Contains(term) ||
            i.Creator.Contains(term) ||
            i.Description.Contains(term));
    }

    if (!string.IsNullOrWhiteSpace(genre))
    {
        var genreTerm = genre.Trim();
        query = query.Where(i => i.Genre == genreTerm);
    }

    if (!string.IsNullOrWhiteSpace(mediaType))
    {
        query = query.Where(i => i.MediaType == mediaType);
    }

    var totalCount = await query.CountAsync();
    var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

    var entities = await query
        .OrderBy(i => i.Title)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    var results = entities.Select(ToResponse).ToList();

    return Results.Ok(new PagedCatalogItemsResponse(
        results,
        page,
        pageSize,
        totalCount,
        totalPages));
});

items.MapGet("/{id:int}", async (int id, AppDbContext db) =>
{
    var item = await db.CatalogItems.FindAsync(id);
    if (item is null)
    {
        return Results.NotFound(new { error = $"Item with id {id} was not found." });
    }

    return Results.Ok(ToResponse(item));
});

items.MapPost("/", async (CatalogItemCreateDto dto, AppDbContext db) =>
{
    var validationError = ValidateDto(dto);
    if (validationError is not null)
    {
        return Results.BadRequest(new { error = validationError });
    }

    var item = new CatalogItem
    {
        Title = dto.Title.Trim(),
        Creator = dto.Creator.Trim(),
        MediaType = dto.MediaType,
        Genre = dto.Genre.Trim(),
        Year = dto.Year,
        Description = dto.Description.Trim(),
        CreatedAt = DateTime.UtcNow
    };

    db.CatalogItems.Add(item);
    await db.SaveChangesAsync();

    return Results.Created($"/api/items/{item.Id}", ToResponse(item));
});

items.MapPut("/{id:int}", async (int id, CatalogItemUpdateDto dto, AppDbContext db) =>
{
    var validationError = ValidateDto(dto);
    if (validationError is not null)
    {
        return Results.BadRequest(new { error = validationError });
    }

    var item = await db.CatalogItems.FindAsync(id);
    if (item is null)
    {
        return Results.NotFound(new { error = $"Item with id {id} was not found." });
    }

    item.Title = dto.Title.Trim();
    item.Creator = dto.Creator.Trim();
    item.MediaType = dto.MediaType;
    item.Genre = dto.Genre.Trim();
    item.Year = dto.Year;
    item.Description = dto.Description.Trim();

    await db.SaveChangesAsync();

    return Results.Ok(ToResponse(item));
});

items.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var item = await db.CatalogItems.FindAsync(id);
    if (item is null)
    {
        return Results.NotFound(new { error = $"Item with id {id} was not found." });
    }

    db.CatalogItems.Remove(item);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();

static CatalogItemResponse ToResponse(CatalogItem item) =>
    new(
        item.Id,
        item.Title,
        item.Creator,
        item.MediaType,
        item.Genre,
        item.Year,
        item.Description,
        item.CreatedAt);

static string? ValidateDto(object dto)
{
    var context = new ValidationContext(dto);
    var results = new List<ValidationResult>();
    if (!Validator.TryValidateObject(dto, context, results, validateAllProperties: true))
    {
        return string.Join(" ", results.Select(r => r.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)));
    }

    return null;
}

public partial class Program;
