# Product API — RESTful Backend Solution

A Clean Architecture .NET 8 Web API for `Product` / `Item` CRUD, built for the CRN Technosoft technical assessment.

## Architecture

```
Solution/
├── src/
│   ├── API/              → Controllers, Program.cs, DI wiring, middleware, Swagger, JWT
│   ├── Application/       → DTOs, service interfaces/implementations, FluentValidation, AutoMapper
│   ├── Domain/             → Entities (Product, Item), custom exceptions
│   └── Infrastructure/     → EF Core DbContext, repositories, Unit of Work, JWT token service
├── tests/
│   ├── Application.Tests/  → xUnit + Moq unit tests for ProductService
│   └── API.Tests/          → xUnit + WebApplicationFactory integration tests (in-memory DB)
├── Dockerfile
├── docker-compose.yml       → API + SQL Server
└── ProductApiSolution.sln
```

Dependencies flow inward: **API → Application → Domain**, with **Infrastructure** implementing Application's interfaces (Repository + Unit of Work pattern), so the domain/business logic has no dependency on EF Core or ASP.NET.

## Tech Stack

- .NET 8 / ASP.NET Core Web API, API versioning (`/api/v1/...`)
- EF Core 8 + SQL Server
- JWT bearer authentication (access + refresh token flow)
- FluentValidation for request validation
- AutoMapper for entity ↔ DTO mapping
- Serilog structured console logging
- Swagger / OpenAPI (Swashbuckle) with JWT "Authorize" support
- xUnit, Moq, FluentAssertions for testing
- Docker + Docker Compose

## Running in Visual Studio

1. Unzip and open `ProductApiSolution.sln` in Visual Studio 2022 (17.8+) — it will restore NuGet packages automatically (needs internet access).
2. Update the SQL Server connection string in `src/API/appsettings.json` (or better, set it via `dotnet user-secrets` — a `UserSecretsId` is already configured on the API project) if you're not using the default Docker SQL Server.
3. Set **API** as the startup project and press F5. On startup, the app automatically applies EF Core migrations (`db.Database.Migrate()`), so make sure SQL Server is reachable first.
4. Swagger UI opens automatically in Development at `/swagger`.

### Generating the initial migration

No migration has been checked in yet since this was authored without a live SQL Server/`dotnet-ef` connection. From the `src/API` folder (with SQL Server running):

```bash
dotnet tool install --global dotnet-ef   # if not already installed
dotnet ef migrations add InitialCreate --project ../Infrastructure --startup-project .
dotnet ef database update --project ../Infrastructure --startup-project .
```

### Demo login credentials

The `/api/v1/auth/login` endpoint is a demo credential check (no user table yet — swap in ASP.NET Identity or your own user store for production):

- Username: `admin`
- Password: `Password123!`

(Configurable via `DemoUser:Username` / `DemoUser:Password` in configuration.)

## Running with Docker

```bash
docker compose up --build
```

This starts SQL Server and the API together. The API listens on `http://localhost:8080`, with Swagger at `http://localhost:8080/swagger` when `ASPNETCORE_ENVIRONMENT=Development`.

## API Endpoints

| Method | Route                     | Auth | Description                        |
|--------|----------------------------|------|-------------------------------------|
| POST   | `/api/v1/auth/login`       | No   | Get JWT access + refresh token      |
| POST   | `/api/v1/auth/refresh`     | No   | Exchange refresh token for new pair |
| GET    | `/api/v1/products`         | No   | Paged list (`pageNumber`, `pageSize`, `search`) |
| GET    | `/api/v1/products/{id}`    | No   | Get one product with its items      |
| POST   | `/api/v1/products`         | Yes  | Create a product                    |
| PUT    | `/api/v1/products/{id}`    | Yes  | Update a product                    |
| DELETE | `/api/v1/products/{id}`    | Yes  | Delete a product                    |

Reads are anonymous and writes require a bearer token, matching the assessment's JWT + refresh-token requirement while keeping the demo easy to exercise in Swagger. Adjust `[Authorize]`/`[AllowAnonymous]` attributes in `ProductsController` if the assessment expects everything locked down.

## Running Tests

```bash
dotnet test
```

`Application.Tests` covers `ProductService` business logic with mocked repositories. `API.Tests` spins up the full API via `WebApplicationFactory`, swapping SQL Server for EF Core's in-memory provider, and checks status codes for the CRUD endpoints (including 401 on unauthenticated writes).

## Notes / What I'd Add Next

- Real user/identity store + refresh-token persistence (currently refresh tokens aren't persisted server-side, so they can't be revoked — fine for a demo, not for production).
- Rate limiting middleware (e.g. `AspNetCoreRateLimit` or the built-in .NET 8 rate limiter) and response caching for the GET endpoints.
- Testcontainers-based integration tests against a real SQL Server for more realistic coverage than the in-memory provider.
