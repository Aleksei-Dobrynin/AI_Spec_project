# =============================================================================
# ArchiCRM Backend - Multi-stage Docker Build
# =============================================================================
# Stage 1: Build .NET 9 application
# Stage 2: Production runtime
# =============================================================================

# -----------------------------------------------------------------------------
# Stage 1: Build
# -----------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copy project files first (better layer caching)
# Note: We only copy src/ projects, not tests/ - they're not needed for production
COPY ai_speck_backend/src/ArchiCRM.Domain/*.csproj ./src/ArchiCRM.Domain/
COPY ai_speck_backend/src/ArchiCRM.Application/*.csproj ./src/ArchiCRM.Application/
COPY ai_speck_backend/src/ArchiCRM.Infrastructure/*.csproj ./src/ArchiCRM.Infrastructure/
COPY ai_speck_backend/src/ArchiCRM.API/*.csproj ./src/ArchiCRM.API/

# Restore dependencies for API project (includes transitive deps)
RUN dotnet restore src/ArchiCRM.API/ArchiCRM.API.csproj

# Copy remaining source code
COPY ai_speck_backend/ ./

# Build and publish
RUN dotnet publish src/ArchiCRM.API/ArchiCRM.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# -----------------------------------------------------------------------------
# Stage 2: Production
# -----------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS production

# Install curl for health checks
RUN apt-get update && apt-get install -y --no-install-recommends curl && \
    rm -rf /var/lib/apt/lists/*

WORKDIR /app

# Create non-root user
RUN groupadd --gid 1001 appgroup && \
    useradd --uid 1001 --gid appgroup --shell /bin/bash --create-home appuser

# Copy published files
COPY --from=build /app/publish .

# Create uploads directory and set permissions
RUN mkdir -p /app/wwwroot/uploads/avatars && \
    chown -R appuser:appgroup /app

# Switch to non-root user
USER appuser

# Expose port
EXPOSE 8080

# Environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "ArchiCRM.API.dll"]
