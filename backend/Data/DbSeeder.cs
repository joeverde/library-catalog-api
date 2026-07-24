using LibraryCatalog.Api.Models;

namespace LibraryCatalog.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.CatalogItems.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;
        var items = new List<CatalogItem>
        {
            new()
            {
                Title = "The Great Gatsby",
                Creator = "F. Scott Fitzgerald",
                MediaType = "Book",
                Genre = "Classic",
                Year = 1925,
                Description = "A portrait of the Jazz Age and the American Dream in Long Island.",
                CreatedAt = now
            },
            new()
            {
                Title = "Dune",
                Creator = "Frank Herbert",
                MediaType = "Book",
                Genre = "Science Fiction",
                Year = 1965,
                Description = "Epic saga of politics, ecology, and destiny on the desert planet Arrakis.",
                CreatedAt = now
            },
            new()
            {
                Title = "The Shining",
                Creator = "Stephen King",
                MediaType = "Book",
                Genre = "Horror",
                Year = 1977,
                Description = "A writer and his family confront supernatural forces in an isolated hotel.",
                CreatedAt = now
            },
            new()
            {
                Title = "Pride and Prejudice",
                Creator = "Jane Austen",
                MediaType = "Book",
                Genre = "Romance",
                Year = 1813,
                Description = "Elizabeth Bennet navigates love, class, and reputation in Regency England.",
                CreatedAt = now
            },
            new()
            {
                Title = "Inception",
                Creator = "Christopher Nolan",
                MediaType = "Movie",
                Genre = "Science Fiction",
                Year = 2010,
                Description = "A thief enters dreams to plant an idea in a target's subconscious.",
                CreatedAt = now
            },
            new()
            {
                Title = "The Godfather",
                Creator = "Francis Ford Coppola",
                MediaType = "Movie",
                Genre = "Crime",
                Year = 1972,
                Description = "The Corleone family's rise and struggles in organized crime.",
                CreatedAt = now
            },
            new()
            {
                Title = "Spirited Away",
                Creator = "Hayao Miyazaki",
                MediaType = "Movie",
                Genre = "Animation",
                Year = 2001,
                Description = "A girl enters a spirit world and must find her way back home.",
                CreatedAt = now
            },
            new()
            {
                Title = "Parasite",
                Creator = "Bong Joon-ho",
                MediaType = "Movie",
                Genre = "Thriller",
                Year = 2019,
                Description = "Two families collide in a darkly comic tale of class and deception.",
                CreatedAt = now
            }
        };

        db.CatalogItems.AddRange(items);
        db.SaveChanges();
    }
}
