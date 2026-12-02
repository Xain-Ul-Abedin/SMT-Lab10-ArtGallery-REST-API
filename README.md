# Online Art Gallery - ASP.NET Core REST API (Lab 10)

RESTful Web API built with ASP.NET Core (.NET 8.0), Entity Framework Core, Microsoft SQL Server LocalDB (`Lab10ArtGalleryDB`), and Swagger UI (`Swashbuckle.AspNetCore`).

## Endpoints
- `GET /api/artworks` — Retrieve all artworks ordered by ID descending
- `GET /api/artworks/{id}` — Retrieve single artwork by ID
- `POST /api/artworks` — Create new artwork (`multipart/form-data`)
- `PUT /api/artworks/{id}` — Update artwork (`multipart/form-data`)
- `DELETE /api/artworks/{id}` — Delete artwork and uploaded media

## Run & Test with Swagger
```bash
dotnet restore
dotnet run
```
Open `http://localhost:5080/swagger` in your browser.
