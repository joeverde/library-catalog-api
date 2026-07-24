using System.ComponentModel.DataAnnotations;

namespace LibraryCatalog.Api.Dtos;

public class CatalogItemCreateDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Creator { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Book|Movie)$", ErrorMessage = "MediaType must be 'Book' or 'Movie'.")]
    public string MediaType { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Genre { get; set; } = string.Empty;

    [Range(1000, 9999)]
    public int Year { get; set; }

    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;
}

public class CatalogItemUpdateDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Creator { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Book|Movie)$", ErrorMessage = "MediaType must be 'Book' or 'Movie'.")]
    public string MediaType { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Genre { get; set; } = string.Empty;

    [Range(1000, 9999)]
    public int Year { get; set; }

    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;
}

public record PagedCatalogItemsResponse(
    IReadOnlyList<CatalogItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public record CatalogItemResponse(
    int Id,
    string Title,
    string Creator,
    string MediaType,
    string Genre,
    int Year,
    string Description,
    DateTime CreatedAt);
