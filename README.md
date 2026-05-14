# Truck ERP Modular Monolith

A .NET 10 REST API assignment solution for an ERP-style system. The current implementation contains two independent business modules:

- Trucks
- Customers

The API is designed as a modular monolith: modules own their business rules, application use cases and persistence model.


## Architecture

```mermaid
flowchart LR
    Client[Client / Swagger / Postman] --> API[ModERP.Api]
    API --> Trucks[ModERP.Modules.Trucks]
    API --> Customers[ModERP.Modules.Customers]
    API --> Infrastructure[module-local Persistence folders]
    Trucks --> Shared[ModERP.Shared]
    Customers --> Shared
    Infrastructure --> Trucks
    Infrastructure --> Customers
    Infrastructure --> DB[(SQLite erp.db)]
```

## Key design choices

- Modular monolith with separate module projects.
- SQLite database stored as `erp.db` for easy local evaluation.
- The repository contains a ready-to-use SQLite `erp.db` file with schema and demo data.
- Thin controllers, application services for use cases, domain entities for business rules.
- FluentValidation for request validation.
- Standardized error responses.
- Paged list responses with total count and total pages.
- Unit tests for domain rules.
- Integration tests for REST endpoints.

Connection string:

```json
"ConnectionStrings": {
  "Default": "Data Source=erp.db"
}
```

## Truck status transition rules

Allowed rules:

- Any status can transition to `OutOfService`.
- `OutOfService` can transition to any status.
- Operational flow must follow: `Loading -> ToJob -> AtJob -> Returning -> Loading`.

Invalid transitions return a `400 Bad Request` problem details response.

## Example endpoints

```http
GET    /api/trucks
GET    /api/trucks/{id}
POST   /api/trucks
PUT    /api/trucks/{id}
DELETE /api/trucks/{id}

GET    /api/customers/{id}
```

## Example filtering and sorting

```http
GET /api/trucks?status=Loading&sortBy=code&sortDirection=asc&page=1&pageSize=20
GET /api/customers?name=contoso&sortBy=name&sortDirection=desc&page=1&pageSize=20
```

## Production notes

For a real ERP deployment, SQLite can be replaced by PostgreSQL or SQL Server without changing module domain/application code. The Infrastructure project owns the persistence implementation.


## Per-module DbContext strategy

The solution uses one logical DbContext per module:

```text
TruckDbContext    -> trucks_Trucks
CustomerDbContext -> customers_Customers
```

Both contexts currently use the same physical SQLite database file, `erp.db`.
SQLite does not support database schemas like PostgreSQL or SQL Server, so table
prefixes are used to express module ownership. In PostgreSQL this could evolve
into separate schemas such as `trucks.Trucks` and `customers.Customers`, and
later into separate physical databases if module boundaries need to become
deployment boundaries.


## Module-local persistence

Both module DbContexts currently use the same physical SQLite database file,
`erp.db`, but table prefixes keep ownership explicit:

```text
trucks_Trucks
customers_Customers
```

This keeps the solution modular while avoiding the operational complexity of
multiple physical databases during the assignment stage.


## Database setup

The project intentionally uses a pre-created SQLite database file:

```text
src/ModERP.Api/erp.db
```

The database already contains the required schema and demo data, so the API does
not run migrations or seed data during startup. This keeps local evaluation simple:
open the solution, run `ModERP.Api`, and use Swagger.

If you want to reset demo data, replace `erp.db` with the original file from the repository.
