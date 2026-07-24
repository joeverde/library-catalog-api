# Library Catalog API

A lightweight ASP.NET Core portfolio project for browsing and managing a personal library of books and movies. Built to demonstrate clean minimal APIs, Entity Framework Core with SQLite, validation, paging, and integration testing.

## Stack

- **.NET 10** — ASP.NET Core minimal APIs
- **Entity Framework Core** — SQLite persistence (`library.db`)
- **Swashbuckle** — Swagger / OpenAPI in Development
- **xUnit + WebApplicationFactory** — integration tests

## Features

- CRUD endpoints for catalog items (books and movies)
- Search by title, creator, or description (`q`)
- Filter by `genre` and `mediaType`
- Paged list responses with `totalCount` and `totalPages`
- Data annotation validation on create/update payloads
- Consistent error JSON: `{ "error": "..." }` for 400/404 responses
- Seeded sample data (~8 items) on first startup

## Run locally

```bash
cd library-catalog-api
dotnet restore
dotnet run --project backend --launch-profile http
```

API base URL: **http://localhost:5102**

Swagger UI (Development): **http://localhost:5102/swagger**

### Configuration

Copy the example settings if you need a local template:

```bash
cp backend/appsettings.Example.json backend/appsettings.json
```

Default connection string:

```json
"ConnectionStrings": {
  "Default": "Data Source=library.db"
}
```

The SQLite database file is created automatically on startup. Delete `library.db` to reset and re-seed.

## Sample API calls

```bash
# List items (paged)
curl "http://localhost:5102/api/items?page=1&pageSize=10"

# Search
curl "http://localhost:5102/api/items?q=Dune"

# Filter by genre
curl "http://localhost:5102/api/items?genre=Horror"

# Get by id
curl "http://localhost:5102/api/items/1"

# Create
curl -X POST "http://localhost:5102/api/items" \
  -H "Content-Type: application/json" \
  -d '{"title":"Neuromancer","creator":"William Gibson","mediaType":"Book","genre":"Cyberpunk","year":1984,"description":"A hacker is hired for one last job."}'

# Update
curl -X PUT "http://localhost:5102/api/items/1" \
  -H "Content-Type: application/json" \
  -d '{"title":"The Great Gatsby","creator":"F. Scott Fitzgerald","mediaType":"Book","genre":"Classic","year":1925,"description":"Updated description."}'

# Delete
curl -X DELETE "http://localhost:5102/api/items/8"
```

See also [`http/catalog.http`](http/catalog.http) for VS Code / Rider REST Client samples.

## Project structure

```
library-catalog-api/
├── backend/
│   ├── Data/           # DbContext, seed data
│   ├── Dtos/           # Request/response models
│   ├── Models/         # CatalogItem entity
│   └── Program.cs      # Minimal API endpoints
├── tests/              # Integration tests (WebApplicationFactory)
├── http/catalog.http   # Sample HTTP requests
├── LibraryCatalog.sln
├── LICENSE
└── README.md
```

## Tests

```bash
dotnet test
```

## Privacy

This API runs locally with a SQLite file on disk. No authentication is required for the demo. Do not expose it publicly without adding auth, rate limiting, and proper secret management.

## Next improvements

- JWT authentication and role-based access
- EF Core migrations instead of `EnsureCreated`
- Full-text search and sorting options
- Docker Compose for one-command startup
- OpenAPI client generation for a frontend

## License

MIT — see [LICENSE](LICENSE).
