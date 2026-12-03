# Library Management API

RESTful Web API for managing books and authors built with **.NET 8**, **Entity Framework Core**, **PostgreSQL**, and **Clean Architecture** principles, accompanied by unit tests using **xUnit** and **NSubstitute**.

---

## Architecture & Tech Stack

- **Runtime & Framework:** .NET 8 (ASP.NET Core Web API)
- **Database & ORM:** PostgreSQL with `Npgsql.EntityFrameworkCore.PostgreSQL`
- **Unit Testing:** xUnit + NSubstitute
- **API Documentation:** Swagger / OpenAPI

### Project Structure

```text
Library_API/
├── src/
│   ├── Library.Domain/          # Core entities (Book, Author)
│   ├── Library.Application/     # DTOs, ServiceResult<T>, interfaces, and business contracts
│   ├── Library.Infrastructure/  # EF Core DbContext, migrations, repositories, and services
│   └── Library.API/             # Controllers, error mapping, and DI configuration
└── tests/
    └── Library.Application.Tests/ # Unit tests for service business rules
```

---

## Key Features & Business Rules

- **Authors & Books CRUD:** Full endpoints for listing, retrieving by ID, creating, updating, and deleting authors and books.
- **Validation & Conflict Handling:**
  - Rejects future publication years (`Validation` / `400 Bad Request`).
  - Validates author existence when creating/updating books.
  - Prevents duplicate ISBNs (`Conflict` / `409 Conflict`) while allowing a book to keep its own ISBN on update.
  - Returns `404 Not Found` when a requested resource does not exist.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/) running locally or remotely

### 1. Configure Database Connection

Update your connection string in `src/Library.API/appsettings.Development.json` (or via User Secrets / Environment Variables):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=LibraryDb;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

### 2. Restore & Apply Migrations

Run from the solution root directory:

```bash
dotnet restore
dotnet ef database update --project src/Library.Infrastructure --startup-project src/Library.API
```

### 3. Run the API

```bash
dotnet run --project src/Library.API
```

Once running, open the Swagger UI URL shown in the terminal (e.g., `http://localhost:5187/swagger`) to test the endpoints.

---

## Running Unit Tests

Execute the unit test suite from the root directory:

```bash
dotnet test
```

Tests isolate business logic in `BookService` by mocking repository interfaces (`IBookRepository`, `IAuthorRepository`) with **NSubstitute** without requiring a live PostgreSQL instance.
