# Bookmark API

A RESTful API for organizing web bookmarks into collections.

Users can:
- Create, update, list, and delete collections.
- Add, update, view, and delete bookmarks.
- Mark bookmarks as favorites.
- Search and filter bookmarks.
- Move bookmarks between collections.
- Merge two collections atomically.

## Built With

- **C# / .NET 10** — ASP.NET Core Web API
- **PostgreSQL** — Relational database
- **Entity Framework Core** — ORM and database migrations
- **Docker Compose** — Container orchestration
- **Caddy** — Reverse proxy and HTTPS

## Prerequisites

You only need:

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Git

Docker Desktop must be running before starting the project.

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/Akil-Dernane/Bookmark-API.git
   cd Bookmark-API
   ```

2. Create your environment file:

   ```powershell
   Copy-Item .env.example .env
   ```

3. Edit `.env` and set your database password.

4. Start the application:

   ```bash
   docker compose up --build -d
   ```

5. Open:

   **https://localhost**

   Health endpoint: **https://localhost/health**

The first startup builds the API image, starts PostgreSQL, applies database migrations, and starts the API behind Caddy.

## Configuration

The application is configured through the root `.env` file. Copy `.env.example` to `.env` and change the values as needed.

| Variable | Example value | Secret? | Description |
|---|---|---|---|
| `DB_NAME` | `bookmarkDb` | No | PostgreSQL database name |
| `DB_USER` | `bookmark` | No | PostgreSQL username |
| `DB_PASSWORD` | `change_this_password` | **Yes** | PostgreSQL password |

**Important:**
- Never commit `.env` or real credentials.
- `.env.example` contains placeholder values only.
- Compose stops with an error if a required variable is missing.
- The API connects to PostgreSQL using the Docker service hostname `db`, not `localhost`.

## Database Migrations

Database migrations are applied automatically during startup by a dedicated, one-off `migrate` container.

The startup sequence is:

1. PostgreSQL starts and passes its health check.
2. The migration container runs the EF Core migration bundle.
3. The API starts only after the migration container exits successfully.
4. Caddy starts and routes HTTPS traffic to the API.

To apply new migrations, rebuild and restart:

```bash
docker compose up --build -d
```

### Reset the Database

To stop the containers while preserving database data:

```bash
docker compose down
```

To delete the database and all stored data:

```bash
docker compose down -v
```

Then start again:

```bash
docker compose up --build -d
```

**Warning:** `docker compose down -v` permanently deletes the PostgreSQL volume.

### Production Considerations

The migration container keeps schema changes separate from API startup. However, automatic migrations during deployment still require care. Production deployments should use controlled migration permissions, backups, and migration compatibility checks before applying schema changes.

## HTTPS and Reverse Proxy

The API runs behind **Caddy**, which acts as the reverse proxy.

- Only Caddy publishes ports `80` and `443`.
- HTTP traffic is redirected to HTTPS.
- The API listens internally on port `8080`.
- PostgreSQL is accessible only inside the Docker network.
- The API is not directly exposed to the host.

### Local HTTPS Certificate

Caddy automatically generates a local certificate for `localhost`.

Your browser may display a certificate security warning because Caddy's local certificate authority is not automatically trusted by your operating system.

For local development, you can proceed to `https://localhost` after reviewing the warning.

For a trusted local certificate, install Caddy's local root certificate into your operating system's trusted certificate store.

### Forwarded Headers

ASP.NET Core processes forwarded headers from Caddy to recognize the original request scheme, host, and client IP.

Only the Caddy container's fixed Docker IP (`172.30.0.2`) is trusted as a proxy.

This is safe in the current setup because the API is not published directly to the host and the trusted proxy is explicitly configured.

## Project Structure

```text
Bookmark-API/
├── API/                  # Controllers, middleware, application entry point
├── Application/          # Use cases, handlers, DTOs, interfaces
├── Domain/               # Entities and business rules
├── Infrastructure/       # EF Core, persistence, repositories
├── .github/              # GitHub templates and configuration
├── .dockerignore         # Docker build context exclusions
├── .env.example          # Example environment configuration
├── .gitignore            # Git exclusions
├── Caddyfile             # Reverse proxy configuration
├── compose.yaml          # Docker Compose services
├── Dockerfile            # Multi-stage API image build
├── Bookmark.slnx         # .NET solution
├── README.md
└── ...
```

## Versioning and Releases

The project follows [Semantic Versioning](https://semver.org/):

- **PATCH** (`1.0.1`): backward-compatible bug fixes.
- **MINOR** (`1.1.0`): backward-compatible features.
- **MAJOR** (`2.0.0`): breaking changes.

Git tags identify source-code versions. Each release has a corresponding GitHub Release with notes describing the changes.

Docker images use the same version as their corresponding Git tag:

```text
Git tag:       v1.0.0
Docker image:  bookmark-api:1.0.0
GitHub Release: v1.0.0
```

The Compose configuration can use the matching versioned image to run a specific release. The development configuration currently builds the image locally.