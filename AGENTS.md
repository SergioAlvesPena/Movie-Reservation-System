# AGENTS.md

# Development Guidelines

These guidelines define the architectural principles, technologies, coding standards, and development practices that must be followed when generating or modifying code in this project.

All code changes must respect these guidelines. If a requirement is unclear or conflicts with the existing implementation, ask for clarification before making architectural changes.

## Technologies

- .NET: 9.0
- Language: C#
- ORM: Entity Framework Core 9
- Database: PostgreSQL 18.6
- Database Provider: Npgsql.EntityFrameworkCore.PostgreSQL 9

Use compatible package versions. Avoid upgrading framework or package versions without explicit approval.

## Architecture

The project follows Clean Architecture, organized into four main layers:

- Domain: Contains core business entities, value objects, domain rules, and business logic.
- Application: Contains use cases, application services, repository interfaces, DTOs, and application-specific business orchestration.
- Infrastructure: Implements external dependencies, including database access, Entity Framework Core configurations, repository implementations, and persistence mechanisms.
- WebApi: Exposes HTTP endpoints, handles requests and responses, configures dependency injection, and acts as the application's entry point.

### Dependency Rules

Dependencies must point inward, toward the core business layers.

- Domain must not depend on Application, Infrastructure, or WebApi.
- Application may depend on Domain but must not depend on Infrastructure or WebApi.
- Infrastructure may depend on Application and Domain to implement their abstractions.
- WebApi may depend on Application and Infrastructure to configure dependency injection and start the application.
- Never introduce circular project references.

### Layer Responsibilities

Domain
- Contains entities and domain models.
- Owns business invariants and domain rules.
- Must remain independent of infrastructure and presentation concerns.
- Must not contain database-specific dependencies.

Application
- Contains use cases and application services.
- Defines repository interfaces and other abstractions required by the application.
- Defines DTOs used for application communication.
- Coordinates business operations without depending on infrastructure implementations.

Infrastructure
- Implements repository interfaces defined in Application.
- Contains Entity Framework Core DbContext and database configurations.
- Handles database persistence and external integrations.
- Must not contain application use cases or business orchestration.

WebApi
- Contains controllers and HTTP-related configurations.
- Handles request validation and HTTP response mapping.
- Registers application and infrastructure dependencies through Dependency Injection.
- Must not contain business logic or direct database access.

## Coding Standards

- Follow SOLID principles.
- Apply Dependency Inversion Principle when defining dependencies between layers.
- Use Dependency Injection instead of manually instantiating application services and repositories.
- Prefer asynchronous methods for I/O operations.
- Use `async` and `await` appropriately.
- Use DTOs for API communication.
- Never expose Domain entities directly through controllers or API responses.
- Keep controllers thin: they should delegate application operations to services or use cases.
- Follow meaningful and consistent naming conventions.
- Keep classes and methods focused on a single responsibility.
- Avoid unnecessary abstractions and premature complexity.
- Use interfaces when they provide a meaningful abstraction or decoupling between layers.
- Handle exceptions appropriately and avoid exposing internal implementation details to API consumers.
- Do not introduce new architectural patterns or dependencies without a clear justification.

## Database

- Use Entity Framework Core 9 with the Npgsql PostgreSQL provider.
- PostgreSQL is the project's relational database.
- All schema changes must be performed through Entity Framework Core migrations.
- Never modify the database schema manually as a substitute for migrations.
- Keep entity configurations and persistence concerns within Infrastructure.
- Use `DbContext` through Dependency Injection.
- Prefer asynchronous EF Core methods for database operations, such as `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`, and `SaveChangesAsync`.
- Avoid loading unnecessary data from the database.
- Use appropriate database constraints and indexes when required by the domain.
- Never hardcode database credentials in source code.
- Store connection strings in configuration and use environment variables or appropriate secret management for sensitive values.
- Do not commit passwords, credentials, or other secrets to version control.

## Repository Pattern

The project must use specific repositories, not a generic repository abstraction.

- Repository interfaces must be defined in the Application layer.
- Repository implementations must be located in the Infrastructure layer.
- Each repository must represent a specific entity or aggregate, such as `UserRepository`, `MovieRepository`, or `ReservationRepository`.
- Each repository must implement its corresponding interface, such as `IUserRepository`, `IMovieRepository`, or `IReservationRepository`.
- Repository implementations must use `AppDbContext` to access PostgreSQL.
- Repositories are responsible for persistence operations, not business rules.
- Application services and use cases must depend on repository interfaces rather than concrete implementations.
- Do not create `GenericRepository<T>`, `IGenericRepository<T>`, or equivalent generic repository abstractions.
- Avoid exposing `IQueryable` outside the Infrastructure layer unless explicitly justified by the application design.
- Use asynchronous repository methods for database operations.

## API Guidelines

- Follow REST principles when designing HTTP endpoints.
- Use appropriate HTTP methods and status codes.
- Validate incoming requests.
- Use request and response DTOs rather than exposing persistence entities.
- Keep API controllers focused on HTTP responsibilities.
- Do not place database queries or business rules directly inside controllers.
- Maintain consistent API response patterns.

## Development Workflow

Before implementing a new feature or modifying existing code:

1. Inspect the existing project structure and relevant files.
2. Understand the responsibilities of the affected layers.
3. Identify existing interfaces, services, entities, and implementations that can be reused.
4. Implement changes in the appropriate layer.
5. Ensure project dependencies follow Clean Architecture rules.
6. Build the solution and resolve compilation errors.
7. When database schemas change, create and apply the appropriate EF Core migration.
8. Avoid modifying unrelated code or introducing unnecessary dependencies.

When requirements are ambiguous, ask questions instead of making assumptions that could affect the architecture or business rules.