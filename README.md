# MovieReservationApi

A movie theater reservation system REST API built with **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, and **PostgreSQL**, structured using Clean Architecture.

## Architecture

```text
MovieReservationSystem.slnx
├── src/
│   ├── MovieReservation.Domain/          # Entities, enums, and domain invariants
│   ├── MovieReservation.Application/     # Use-case services, DTOs, exceptions, repository/security interfaces
│   ├── MovieReservation.Infrastructure/  # AppDbContext, EF configurations, migrations, repositories, PBKDF2 & JWT
│   └── MovieReservation.API/             # Controllers, JWT auth setup, ProblemDetails exception handler, OpenAPI
└── tests/
    └── MovieReservation.Tests/           # Unit tests and PostgreSQL concurrency integration tests (xUnit)
```

### Layer Dependencies

- `MovieReservation.Domain` has zero external package dependencies.
- `MovieReservation.Application` depends only on `MovieReservation.Domain`.
- `MovieReservation.Infrastructure` implements Application interfaces using `Npgsql.EntityFrameworkCore.PostgreSQL` and `System.IdentityModel.Tokens.Jwt`.
- `MovieReservation.API` wires Application and Infrastructure, configures JWT Bearer authentication, and exposes HTTP endpoints.

## Key Features & Data Integrity

- **JWT Authentication & Role-Based Authorization:** `Customer` and `Admin` roles with PBKDF2-SHA256 salted password hashing (`Rfc2898DeriveBytes.Pbkdf2`, 100,000 iterations) and constant-time verification (`CryptographicOperations.FixedTimeEquals`).
- **Atomic Hall & Seat Creation:** `Hall` manages its `Seat` collection as an aggregate root (`Hall.AddSeat`), persisting the hall and all seats in a single `SaveChangesAsync` transaction.
- **Database-Enforced No Double-Booking:** `ReservationSeats` enforces a PostgreSQL partial unique index on `("ShowtimeId", "SeatId") WHERE "IsActive" = true`, guaranteeing concurrent requests cannot book the same seat twice while allowing re-booking after cancellation (`Reservation.Cancel()`).
- **Database-Enforced No Overlapping Showtimes:** Uses PostgreSQL `btree_gist` and an exclusion constraint (`EXCLUDE USING gist ("HallId" WITH =, tstzrange("StartTime", "EndTime", '[)') WITH &&)`) alongside `CK_Showtimes_StartBeforeEnd` so overlapping showtimes in the same hall are rejected even under concurrent inserts, while back-to-back adjacent showtimes are permitted.
- **Tiered Seat Pricing:** Seat prices are calculated as `Math.Round(BasePrice * PriceMultiplier, 2, MidpointRounding.AwayFromZero)` consistently across seat map previews and finalized reservations.
- **Unified Error Responses:** `GlobalExceptionHandler` translates application exceptions (`ValidationException`, `UnauthorizedException`, `ForbiddenException`, `NotFoundException`, `ConflictException`) and PostgreSQL `UniqueViolation` (`23505`) / `ExclusionViolation` (`23P01`) errors into RFC 7807 `ProblemDetails` responses.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [PostgreSQL](https://www.postgresql.org/) (with `btree_gist` extension available — included in standard PostgreSQL contrib/core packages)

## Configuration & Secrets

`appsettings.json` intentionally contains **no** database credentials or JWT signing keys. Configure secrets via **.NET User Secrets** for local development or **Environment Variables** in staging/production.

Required secrets:

- `ConnectionStrings:DefaultConnection` (env var: `ConnectionStrings__DefaultConnection`)
- `Jwt:SecretKey` (env var: `Jwt__SecretKey`) — must be at least **32 bytes** long.

### Local Development Setup (User Secrets)

```bash
dotnet user-secrets init --project src/MovieReservation.API/MovieReservationApi.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=MovieReservationDb;Username=postgres;Password=YOUR_PASSWORD" --project src/MovieReservation.API/MovieReservationApi.csproj
dotnet user-secrets set "Jwt:SecretKey" "$(openssl rand -base64 48)" --project src/MovieReservation.API/MovieReservationApi.csproj
```

### Apply Database Migrations

Restore local tools (`dotnet-ef` is configured in `dotnet-tools.json`) and apply migrations:

```bash
dotnet tool restore
dotnet ef database update --project src/MovieReservation.Infrastructure --startup-project src/MovieReservation.API
```

### Run the API

```bash
dotnet run --project src/MovieReservation.API/MovieReservationApi.csproj
```

In `Development`, OpenAPI JSON is exposed via `app.MapOpenApi()` (default launch profile URLs: `http://localhost:5111` and `https://localhost:7219`). Sample HTTP requests are available in `src/MovieReservation.API/MovieReservationApi.http`.

## API Endpoints

### Auth (`/api/auth`)

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Public | Register a new `Customer` account and return a JWT |
| `POST` | `/api/auth/login` | Public | Authenticate credentials and return a JWT |

### Movies (`/api/movies`)

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/api/movies?genre=` | Public | List movies (optional case-insensitive genre filter) |
| `GET` | `/api/movies/{id}` | Public | Get movie details by ID |
| `POST` | `/api/movies` | `Admin` | Create a new movie |
| `DELETE` | `/api/movies/{id}` | `Admin` | Delete a movie |

### Halls (`/api/halls`)

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/api/halls` | Public | List all halls with their ordered seats |
| `GET` | `/api/halls/{id}` | Public | Get hall details and seats by ID |
| `POST` | `/api/halls` | `Admin` | Atomically create a hall with its seats |

### Showtimes (`/api/showtimes`)

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/api/showtimes?movieId=&hallId=` | Public | List upcoming showtimes |
| `GET` | `/api/showtimes/{id}/seats` | Public | View showtime seat map with prices and availability |
| `POST` | `/api/showtimes` | `Admin` | Schedule a showtime (computes `EndTime` from movie duration and prevents overlaps) |

### Reservations (`/api/reservations`)

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| `POST` | `/api/reservations` | Authenticated | Reserve one or more available seats for an upcoming showtime |
| `GET` | `/api/reservations/my` | Authenticated | List current user's reservations |
| `GET` | `/api/reservations/{id}` | Owner or `Admin` | Get reservation details by ID |
| `POST` | `/api/reservations/{id}/cancel` | Owner or `Admin` | Cancel a confirmed reservation before showtime starts and release seats |

## Running Tests

The test suite includes unit tests (services, password hashing, JWT generation/validation) and real PostgreSQL concurrency tests (ephemeral per-test databases migrated and dropped automatically).

```bash
dotnet test MovieReservationSystem.slnx
```

By default, PostgreSQL integration tests connect using `Host=localhost;Port=5432;Username=postgres`. Override this if needed via `TEST_POSTGRES_CONNECTION`:

```bash
TEST_POSTGRES_CONNECTION="Host=localhost;Port=5432;Username=postgres;Password=YOUR_PASSWORD" dotnet test MovieReservationSystem.slnx
```

## License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.
