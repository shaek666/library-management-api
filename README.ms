# Library Management API

An ASP.NET Core Web API homework project using Entity Framework Core and PostgreSQL for a simple library management workflow.

## Features

- Add books
- Register members
- Borrow books as loans
- View active loans with related book and member details
- Automatic audit logging with an EF Core save interceptor

## Tech Stack

- ASP.NET Core Web API
- Entity Framework Core 10
- PostgreSQL
- Minimal API endpoints

## Database

The project is configured to connect to PostgreSQL with:

- Host: `localhost`
- Port: `5432`
- Username: `postgres`
- Password: `postgres`
- Database: `thirdclassdb`

## Local Setup

1. Start PostgreSQL in Docker.
2. Apply the EF Core migration:

   ```bash
   dotnet ef database update
   ```

3. Run the API:

   ```bash
   dotnet run
   ```

## Endpoints

- `POST /api/books`
- `POST /api/members`
- `POST /api/loans`
- `GET /api/loans`

## Notes

- `IsActive` for members is set on the server.
- Loan creation reduces `Book.AvailableCopies` by 1.
- The `AuditInterceptor` writes an `AuditLog` row for each added, modified, or deleted entity.