# PersonDirectory

PersonDirectory is a small ASP.NET Core Web API for managing people, cities, person-to-person relations, and person images.

The solution is organized into three projects:

- `PersonDirectory.EntryPoint`: HTTP API, Swagger, middleware, request models
- `PersonDirectory.Core`: domain model, DTOs, use case contracts and implementations
- `PersonDirectory.Infrastructure`: EF Core persistence, repositories, local file storage, seed data

## What The Application Does

The API supports:

- creating, updating, reading, and deleting persons
- assigning persons to cities
- attaching phone numbers to persons
- uploading a person image
- creating and removing person relations
- searching persons with filters and paging
- listing cities
- generating a related-persons aggregate report

## Current Runtime Behavior

The current codebase runs with:

- `.NET 8`
- ASP.NET Core Web API
- Swagger / Swashbuckle
- EF Core `InMemory` provider
- local filesystem image storage under `wwwroot/images`
- JSON-based city seed data loaded at startup

Important note:

- The app currently does **not** use SQL Server at runtime.
- `src/Infrastructure/PersonDirectory.Infrastructure/InfrastructureAssembly.cs` configures `UseInMemoryDatabase("PersonDirectory")`.
- `db/init.sql` is therefore only a reference SQL script and is not part of the active startup flow.

## Project Structure

```text
src/
├── Core/
│   └── PersonDirectory.Core/
│       ├── Application/
│       │   ├── DTOs/
│       │   ├── Ports/
│       │   │   ├── Driven/
│       │   │   └── Driver/
│       │   └── UseCases/
│       │       ├── Cities/
│       │       └── Persons/
│       ├── Domain/
│       └── Exceptions/
├── Infrastructure/
│   └── PersonDirectory.Infrastructure/
│       ├── Adapters/Driven/Persistence/EfCore/
│       ├── Adapters/Driven/Storage/
│       └── InfrastructureAssembly.cs
└── EntryPoint/
    └── PersonDirectory.EntryPoint/
        ├── Controllers/
        ├── Middleware/
        ├── Filters/
        ├── Models/
        ├── Startup/
        └── Program.cs
```

## Architecture

The dependency flow is:

```text
EntryPoint -> Core <- Infrastructure
```

In practice:

- EntryPoint depends on driver ports such as `IPersonUseCase` and `ICityUseCase`
- Core contains domain rules and use case orchestration
- Infrastructure implements driven ports such as repositories, unit of work, localization, and image storage

### Dependency Inversion Principle

The project follows the Dependency Inversion Principle by keeping high-level application flow dependent on abstractions instead of concrete implementations.

- EntryPoint depends on Core driver ports such as `IPersonUseCase` and `ICityUseCase`
- Core use cases depend on driven ports such as `IPersonRepository`, `ICityRepository`, `IUnitOfWork`, and `IImageStorage`
- Infrastructure provides the concrete implementations for those ports
- dependency wiring is done at startup through DI registration and assembly scanning

In simplified form:

```text
Controllers -> UseCase Interfaces -> UseCase Implementations -> Repository Interfaces -> Infrastructure Implementations
```

This keeps the HTTP layer isolated from persistence details and allows infrastructure concerns to change without rewriting the API or domain rules.

## Main Components

### EntryPoint

Key files:

- `Program.cs`: app bootstrap
- `Startup/DependencyInjection.cs`: service registration and middleware pipeline
- `Controllers/PersonsController.cs`
- `Controllers/CitiesController.cs`
- `Controllers/ReportsController.cs`
- `Middleware/ErrorHandlingMiddleware.cs`
- `Middleware/RequestCultureMiddleware.cs`
- `Filters/ValidateModelAttribute.cs`

Responsibilities:

- expose HTTP endpoints
- validate request models
- generate Swagger/OpenAPI
- return localized error payloads

### Core

Key files:

- `Application/Ports/Driver/IPersonUseCase.cs`
- `Application/Ports/Driver/ICityUseCase.cs`
- `Application/UseCases/Persons/PersonUseCase.cs`
- `Application/UseCases/Cities/CityUseCase.cs`
- `Domain/Entities/Person/Person.cs`
- `Domain/Entities/City/City.cs`

Responsibilities:

- business rules
- person lifecycle operations
- city lookup operations
- relation handling
- search and reporting DTOs

### Infrastructure

Key files:

- `InfrastructureAssembly.cs`
- `Adapters/Driven/Persistence/EfCore/AppDbContext.cs`
- `Adapters/Driven/Persistence/EfCore/Repositories/PersonRepository.cs`
- `Adapters/Driven/Persistence/EfCore/Repositories/CityRepository.cs`
- `Adapters/Driven/Persistence/EfCore/Seed/DbSeeder.cs`
- `Adapters/Driven/Persistence/EfCore/Seed/Cities.seed.json`
- `Adapters/Driven/Storage/LocalImageStorage.cs`

Responsibilities:

- EF Core database access
- repository implementations
- startup seed data
- local image persistence

## Build And Run

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build PersonDirectory.sln
```

Run the API:

```bash
dotnet run --project src/EntryPoint/PersonDirectory.EntryPoint
```

The launch profile is configured for:

- `https://localhost:5001`
- `http://localhost:5000`

Swagger UI opens at:

- `https://localhost:5001/swagger`
- `http://localhost:5000/swagger`

Build status at the time of this README update:

- `dotnet build PersonDirectory.sln` succeeds

## Startup Flow

At startup the app:

1. builds the ASP.NET Core host
2. registers Core services via assembly scanning
3. registers Infrastructure services
4. configures an EF Core in-memory database
5. ensures the database is created
6. seeds cities from `Cities.seed.json`
7. configures Swagger, middleware, static files, and controllers

## Data Storage

### Database

Current runtime database:

- EF Core InMemory provider

This means:

- data is not persisted like a real SQL Server database
- the app seeds cities when the database is empty
- the SQL connection string in `appsettings.json` is currently not used by the running application

### Images

Images are stored locally.

Default image root:

- `wwwroot/images`

The returned public path format is:

- `images/<generated-file-name>`

Allowed image extensions:

- `.jpg`
- `.jpeg`
- `.png`
- `.gif`
- `.webp`

## Seed Data

City seed data lives in:

- [Cities.seed.json](src/Infrastructure/PersonDirectory.Infrastructure/Adapters/Driven/Persistence/EfCore/Seed/Cities.seed.json)

Seed behavior:

- the JSON file contains Latin city names only
- seed data is embedded as an assembly resource
- `DbSeeder` loads and inserts cities if the `Cities` table/set is empty
- the original city source list was taken from: <https://gist.github.com/NodarDavituri/f2b61ae7a3b4106811c2>

## API Endpoints

### Persons

- `POST /api/persons`
- `PUT /api/persons/{id}`
- `DELETE /api/persons/{id}`
- `GET /api/persons/{id}`
- `POST /api/persons/{id}/image`
- `POST /api/persons/{id}/relations`
- `DELETE /api/persons/{id}/relations/{relatedId}/{type}`
- `GET /api/persons`

### Cities

- `GET /api/cities`

### Reports

- `GET /api/reports/related-persons`

## Request Models

### Create / Update Person

Fields:

- `FirstName`
- `LastName`
- `Gender`
- `PersonalNumber`
- `BirthDate`
- `CityId`
- `Phones`

### Add Relation

Fields:

- `RelatedPersonId`
- `Type`

### Search Persons

Query parameters:

- `quick`
- `firstName`
- `lastName`
- `personalNumber`
- `gender`
- `cityId`
- `birthDateFrom`
- `birthDateTo`
- `page`
- `pageSize`

## Validation And Error Handling

Validation happens in two places:

- request model validation through `ValidateModelAttribute`
- domain validation inside Core entities and value objects

Error handling is centralized in `ErrorHandlingMiddleware`.

Typical responses:

- `400 Bad Request` for model validation or domain rule violations
- `404 Not Found` when entities such as person, city, or relation are missing
- `500 Internal Server Error` for unexpected failures

Errors are localized through the `ILocalizer` implementation in Infrastructure.

## Swagger

Swagger is enabled in all environments in the current pipeline.

The controllers include:

- operation summaries
- richer operation descriptions
- base-controller constants for Swagger text reuse

## Notable Domain Rules

Current business rules enforced by the code include:

- city must exist before creating or updating a person
- personal number must be unique
- self-relations are not allowed
- duplicate relations of the same type are not allowed
- image uploads must use an allowed file extension

## SQL Script Status

`db/init.sql` exists, but it does not represent the active runtime path.

Use it as:

- a reference schema
- a starting point if you later switch the app to SQL Server

Do not treat it as the current startup mechanism. The running app seeds an in-memory EF Core store instead.

## If You Want Real SQL Server

The repository layer already references EF Core SQL Server packages, but the app is not wired to use them yet.

To switch to SQL Server you would need to:

1. replace `UseInMemoryDatabase("PersonDirectory")` in `InfrastructureAssembly.cs`
2. point the app to a real connection string
3. add and apply EF Core migrations
4. decide whether seed data should stay runtime-based or move to a migration/init path

## Repository Notes

Current repository behavior:

- city listing is ordered by name
- person search supports quick search and detailed filters
- related persons report groups relations by person and relation type
- person details load city, phones, and relations

## Limitations / Current State

This README reflects the code as it exists now. A few important realities:

- no automated test project is currently present in the solution
- runtime persistence is in-memory, not SQL Server
- `db/init.sql` is not executed by the application
- Swagger is available and should be treated as the primary live API reference

## Useful Commands

Build solution:

```bash
dotnet build PersonDirectory.sln
```

Run API:

```bash
dotnet run --project src/EntryPoint/PersonDirectory.EntryPoint
```

Run with launch profile behavior from IDE:

- start `PersonDirectory.EntryPoint`
- open `/swagger`

## External References

- City source list: <https://gist.github.com/NodarDavituri/f2b61ae7a3b4106811c2>
- Dependency injection library used in the project (`DiÆon`): <https://github.com/Roma1011/Di-on>
