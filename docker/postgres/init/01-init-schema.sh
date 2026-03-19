#!/bin/bash
# =============================================================================
# ArchiCRM Database Initialization Script
# =============================================================================
# This script runs ONLY on first container start (when database is empty).
# PostgreSQL executes all scripts in /docker-entrypoint-initdb.d/ alphabetically.
# =============================================================================

set -e

echo "=== ArchiCRM Database Initialization ==="

# Check if database already has tables
TABLES=$(psql -U "$POSTGRES_USER" -d "$POSTGRES_DB" -t -c \
  "SELECT count(*) FROM information_schema.tables WHERE table_schema='public';" | xargs)

if [ "$TABLES" -eq 0 ]; then
  echo "Database is empty. Running migrations..."

  # Apply migrations in order
  for migration in /db-migrations/archCRM_migration_*.sql; do
    if [ -f "$migration" ]; then
      echo "Applying: $(basename $migration)"
      psql -U "$POSTGRES_USER" -d "$POSTGRES_DB" -f "$migration"
    fi
  done

  echo "=== Database initialization complete ==="
else
  echo "Database already initialized ($TABLES tables found). Skipping migrations."
fi
