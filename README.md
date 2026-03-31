# PrintApp

A simple multi-tenant print job management backend in C# and ASP.NET Core.

## Overview

Purpose: manage print jobs for multiple tenants in a single application instance. The API lets you create a new print job, list jobs, and fetch a specific job.

## Tech Stack

- .NET 10
- ASP.NET Core Web API
- EF Core with SQLite
- Built-in OpenAPI support

## Architecture

3-layer design:
```
┌─────────────┐
│    Web      │  REST endpoints, DTOs, validation
├─────────────┤
│  Service    │  Business logic, tenant validation
├─────────────┤
│ Repository  │  EF Core data access
└─────────────┘
```

Foreign keys are kept as simple scalar fields on the entities instead of navigation properties.

## Data Model

```
┌──────────────────┐
│   tenant         │
├──────────────────┤
│ id (PK, UUID)    │
│ name             │
│ created_at       │
└──────────────────┘
         ↑
         │
         ├──────────────────┬──────────────────┐
         │                  │                  │
┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
│   app_user       │ │   printer        │ │   print_job      │
├──────────────────┤ ├──────────────────┤ ├──────────────────┤
│ id (PK)          │ │ id (PK)          │ │ id (PK)          │
│ tenant_id (FK)   │ │ tenant_id (FK)   │ │ tenant_id (FK)   │
│ email            │ │ name             │ │ user_id          │
│ display_name     │ │ location         │ │ printer_id       │
└──────────────────┘ └──────────────────┘ │ title            │
                                          │ pages            │
                                          │ status           │
                                          │ created_at       │
                                          └──────────────────┘
```

## API Endpoints

Every `/api` request requires an `X-Tenant-Id` header. Data is always scoped to that tenant.

Base path: `/api`

| Method | Endpoint         | Purpose                |
|--------|------------------|------------------------|
| POST   | `/api/jobs`      | Create a new print job |
| GET    | `/api/jobs`      | List jobs              |
| GET    | `/api/jobs/{id}` | Get a specific job     |

### Example Requests

```bash
curl -X POST http://localhost:8080/api/jobs \
  -H "X-Tenant-Id: 123e4567-e89b-12d3-a456-426614174000" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": 1,
    "printerId": 1,
    "title": "Quarterly Report",
    "pages": 25
  }'
```

```bash
curl -X GET http://localhost:8080/api/jobs \
  -H "X-Tenant-Id: 123e4567-e89b-12d3-a456-426614174000"
```

```bash
curl -X GET http://localhost:8080/api/jobs/1 \
  -H "X-Tenant-Id: 123e4567-e89b-12d3-a456-426614174000"
```

### Filtering & Pagination

```
GET /api/jobs?status=Completed&userId=1&page=0&size=10
```

Supports:
- `status`
- `userId`
- `printerId`
- `page`
- `size`

## Multi-Tenancy Implementation

### TenantMiddleware

- Runs before the controller for `/api` requests
- Reads `X-Tenant-Id`
- Validates that it is a UUID and that the tenant exists
- Returns `400` when the header is missing, invalid, or unknown

### TenantContext

- Uses `AsyncLocal<Guid?>` to hold the current tenant for the request
- Service layer reads the tenant from the context

### Repository Layer

Repositories always include tenant scoping in their queries.

## Project Structure

```text
src/PrintApp.Api/
├── appsettings.json
├── appsettings.Development.json
├── PrintApp.Api.csproj
├── PrintApp.Api.http
├── Program.cs
├── Properties/
│   └── launchSettings.json
├── Data/
│   ├── DbSeeder.cs
│   └── PrintAppDbContext.cs
├── Domain/
│   ├── JobStatus.cs
│   ├── PrintJobEntity.cs
│   ├── PrinterEntity.cs
│   ├── TenantEntity.cs
│   └── UserEntity.cs
├── Exception/
│   ├── BadRequestException.cs
│   └── ResourceNotFoundException.cs
├── Repository/
│   ├── JobListQuery.cs
│   ├── PrintJobRepository.cs
│   ├── PrinterRepository.cs
│   ├── TenantRepository.cs
│   └── UserRepository.cs
├── Service/
│   └── JobService.cs
├── Tenant/
│   ├── TenantContext.cs
│   └── TenantMiddleware.cs
└── Web/
    ├── JobController.cs
    ├── Dto/
    │   ├── CreateJobRequest.cs
    │   ├── JobResponse.cs
    │   └── PagedResponse.cs
    └── Error/
        ├── ApiExceptionMiddleware.cs
        └── ErrorResponse.cs
```

## Database Setup

The app uses a local SQLite file:

- Database file: `src/PrintApp.Api/printapp.db`
- Schema is created automatically on startup
- Demo data is seeded automatically on first run

Seeded demo records:

- Tenant ID: `123e4567-e89b-12d3-a456-426614174000`
- User IDs: `1`, `2`
- Printer IDs: `1`, `2`

## Error Handling

Errors return JSON in this shape:

```json
{
  "code": "ERROR_CODE",
  "message": "Human-readable message"
}
```

## Run It

```bash
dotnet run --project src/PrintApp.Api
```

Application URL: [http://localhost:8080](http://localhost:8080)
