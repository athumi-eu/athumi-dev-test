# Recruitment – orders

A small ordering system. Users place orders, and a notification is created asynchronously for every new order.

| Part | Address |
| --- | --- |
| Api (orders and notifications) | http://localhost:5101 (Swagger at `/swagger`) |
| Processor.Api (handles messages) | http://localhost:5102 (only `/health`) |
| ClientApp (Vue) | http://localhost:8080 |
| RabbitMQ management | http://localhost:15672 (junior / junior) |
| PostgreSQL | localhost:5432, database `recruitment` (junior / junior) |

See `AGENTS.md` for the structure of the solution and the conventions.

## Requirements

- .NET 10 SDK
- Docker Desktop
- Node.js 22 or newer

## Getting started

1. Start PostgreSQL and RabbitMQ:

   ```powershell
   docker compose up -d
   ```

2. Start the Api and the Processor.Api, each in its own terminal (or from your IDE):

   ```powershell
   dotnet run --project Be.Vlaanderen.Athumi.Recruitment.Api
   dotnet run --project Be.Vlaanderen.Athumi.Recruitment.Processor.Api
   ```

   On startup the database is migrated. The Api seeds it with sample data.

3. Start the frontend:

   ```powershell
   cd ClientApp
   npm install
   npm run serve
   ```

4. Open http://localhost:8080.

## Useful commands

```powershell
# All .NET tests (including the architecture tests)
dotnet test

# Frontend tests and type check
cd ClientApp
npm run test:unit -- --run
npm run type-check

# Add an EF Core migration
dotnet tool restore
dotnet ef migrations add <MigrationName> --project Be.Vlaanderen.Athumi.Recruitment.DataAccess --output-dir Migrations

# Start over with an empty database
docker compose down -v
```

The Api contains an `.http` file with sample requests (works in Rider, Visual Studio and VS Code).
