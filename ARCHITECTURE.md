# Architecture

## 1. Project References

The solution contains four projects with dependencies pointing inward:

```text
Domain
  ↑
Application
  ↑
Infrastructure

API → Application
API → Infrastructure
```

| Project | References |
|---|---|
| Domain | None |
| Application | Domain |
| Infrastructure | Application |
| API | Application, Infrastructure |

The Domain project is independent. Application defines the interfaces it needs, while Infrastructure implements them. API is the composition root that connects the layers.

## 2. Responsibilities and Main Classes

### Domain

Contains business entities, invariants, constraints, and domain exceptions.

- `Collection` — protects collection name, description, and UTC creation date.
- `Bookmark` — protects bookmark title, URL, note, favorite state, and collection assignment.
- `BookmarkConstraints` and `CollectionConstraints` — centralize entity constraints.
- `UrlNormalizer` — validates and normalizes HTTP/HTTPS URLs.
- `InvalidBookmarkException` and `InvalidCollectionException` — represent domain rule violations.

### Application

Contains use cases and the abstractions required by those use cases.

- `CreateCollectionHandler`, `UpdateCollectionHandler`, and `DeleteCollectionHandler`.
- `CreateBookmarkHandler`, `UpdateBookmarkHandler`, and `MoveBookmarkHandler`.
- `MergeCollectionsHandler` — coordinates collection merging.
- Query handlers such as `GetCollectionHandler` and `ListBookmarksHandler`.
- DTOs, commands, queries, validators, and `BookmarkOptions`.
- Persistence interfaces: `ICollectionRepository`, `IBookmarkRepository`, and `IUnitOfWork`.
- Query interfaces: `ICollectionQueries` and `IBookmarkQueries`.
- `IClock` — abstracts access to UTC time.

### Infrastructure

Implements persistence and external technical details.

- `BookmarkDbContext` — EF Core database context.
- `CollectionConfiguration` and `BookmarkConfiguration` — entity mappings.
- `CollectionRepository` and `BookmarkRepository` — repository implementations.
- `UnitOfWork` — commits database changes.
- `CollectionQueries` and `BookmarkQueries` — read-side query implementations.
- `SystemClock` — implements `IClock`.
- EF Core migrations — manage database schema changes.

### API

Contains the HTTP interface and application entry point.

- `CollectionsController` and `BookmarksController` — expose API endpoints.
- Request contracts — define incoming HTTP request data.
- `GlobalExceptionHandler` — converts exceptions into ProblemDetails responses.
- `ApiServiceExtensions` — configures health checks, exception handling, and forwarded headers.
- `Program` — configures and starts the application.

## 3. Example Request Flow

Example: creating a collection.

1. `POST /api/collections` reaches `CollectionsController`.
2. The controller converts `CreateCollectionRequest` into `CreateCollectionCommand`.
3. `CreateCollectionHandler` validates the command using `CreateCollectionValidator`.
4. The handler checks for an existing collection name through `ICollectionRepository`.
5. It creates a `Collection` entity using the injected `IClock`.
6. `CollectionRepository` adds the entity to `BookmarkDbContext`.
7. `IUnitOfWork.SaveChangesAsync` commits the changes through EF Core.
8. The handler returns the collection ID.
9. The controller returns HTTP 201 with a Location header.

The controller does not directly access EF Core or implement business rules.

## 4. Query Strategy

Queries use separate interfaces:

- `ICollectionQueries`
- `IBookmarkQueries`

Their implementations live in Infrastructure and use EF Core directly.

Queries:
- Use `AsNoTracking()` when retrieving entities for reads.
- Project directly into DTOs using `Select`.
- Apply filtering, sorting, and pagination in the database.
- Do not expose `IQueryable` outside Infrastructure.

**Decision:** Query handlers use dedicated query interfaces instead of reading through repositories.

**Trade-off:** This creates additional interfaces and implementations, but keeps read operations separate from aggregate persistence and avoids loading full entities when only DTOs are needed.
Repositories handle entity persistence and retrieval. Dedicated query implementations handle read operations, using `AsNoTracking()` and DTO projections.

## 5. Dependency Injection Lifetimes

| Registration | Lifetime | Reason |
|---|---|---|
| Feature handlers | Scoped | One instance per HTTP request and its operation scope. |
| `CreateCollectionValidator` | Scoped | Used within the collection creation operation. |
| `BookmarkDbContext` | Scoped | EF Core context is designed for a unit-of-work scope. |
| Repositories | Scoped | Share the request's DbContext. |
| Query implementations | Scoped | Share the request's DbContext. |
| `UnitOfWork` | Scoped | Commits changes tracked by the scoped DbContext. |
| `IClock` / `SystemClock` | Singleton | Stateless implementation with no scoped dependencies. |
| `BookmarkOptions` | Options pattern | Validated at application startup. |

Each layer registers its own services through an extension method:
- `AddApplication`
- `AddInfrastructure`
- `AddApi`

Scope validation and build validation are enabled in the application startup configuration.

## 6. Business Rule Placement

| Rule | Location | Reason |
|---|---|---|
| URL validation and normalization | `UrlNormalizer` and `Bookmark` | Centralizes HTTP/HTTPS validation, host normalization, and trailing-slash handling. |
| Duplicate bookmark URL | `CreateBookmarkHandler`, `MergeCollectionsHandler`, `BookmarkRepository`, `BookmarkConfiguration` | Application checks before writing; a unique database index enforces the rule per collection. |
| Collection name uniqueness | `CreateCollectionHandler`, `CollectionRepository`, `CollectionConfiguration` | Application checks for conflicts; a unique computed-column index enforces case-insensitive uniqueness. |
| Maximum bookmarks per collection | `BookmarkOptions`, `CreateBookmarkHandler`, `MergeCollectionsHandler` | One configurable limit is shared by creation and merging. |
| Atomic collection merge | `MergeCollectionsHandler`, `UnitOfWork` | Coordinates all changes and commits them in one database save operation. |

Domain entities do not access the database, HTTP context, or system clock.

## 7. Docker and Hosting Decisions

### Multi-stage Dockerfile

The Dockerfile uses:
- A .NET SDK image for restore, compilation, publishing, and migration bundle generation.
- An ASP.NET runtime image for execution.

This keeps build tools out of the final runtime image and reduces its contents.

Project files are copied before source files so Docker can reuse the restore layer when only application code changes.

The final container runs as a non-root user and uses the exec form of its entry point.

### Docker Compose

Compose runs three main services:

- `db` — PostgreSQL with a named persistent volume and health check.
- `migrate` — runs the EF Core migration bundle as a one-off container.
- `api` — starts only after the migration container completes successfully.
- `proxy` — Caddy publishes ports 80 and 443 and forwards requests to the API.

The database and API ports are not published to the host.

### Migration Approach and Risk

A dedicated migration container runs the generated EF Core migration bundle.

This separates schema updates from API startup and avoids having every API instance independently attempt migrations.

The production risk is that a migration can fail or introduce a schema incompatible with the running application. Production deployments should use controlled migration permissions, backups, and compatibility checks.

### Forwarded Headers and Trusted Proxy

Caddy forwards the original request scheme, host, and client IP.

ASP.NET Core processes forwarded headers before HTTPS redirection and trusts only the configured Caddy address: `172.30.0.2`.

This is appropriate for the current Docker setup because the API is not directly published to the host and the proxy has a fixed address on the private Docker network.

The trust configuration must be reviewed if the network or proxy topology changes.

## 8. Honest Compromises

1. **No authentication:** The API does not implement authentication or authorization. This is intentional because authentication is outside the project's scope.
2. **Manual acceptance testing:** Automated tests are not included in this project stage. API behavior is checked manually using `requests.http` and the documented acceptance scenarios.