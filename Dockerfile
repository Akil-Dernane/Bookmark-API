
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0.401 AS build
WORKDIR /src

ENV PATH="$PATH:/root/.dotnet/tools"

RUN dotnet tool install dotnet-ef --version 10.0.12

# Copy project files first for dependency caching
COPY ["Bookmark.slnx", "./"]
COPY ["API/API.csproj", "API/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]

# Restore dependencies
RUN dotnet restore "Bookmark.slnx"

# Copy source code
COPY . .

# Publish application
RUN dotnet publish "API/API.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore

# Generate EF Core migration bundle
RUN ConnectionStrings__Default="Host=localhost;Port=5432;Database=bookmark;Username=bookmark;Password=build-only" \
    dotnet ef migrations bundle \
    --project Infrastructure \
    --startup-project API \
    --configuration Release \
    --output /app/efbundle

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS final
WORKDIR /app

# Run as non-root
USER $APP_UID

COPY --from=build /app/publish .
COPY --from=build /app/efbundle .

EXPOSE 8080

ENTRYPOINT ["dotnet", "API.dll"]
