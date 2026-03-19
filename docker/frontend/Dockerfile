# =============================================================================
# ArchiCRM Frontend - Multi-stage Docker Build
# =============================================================================
# Stage 1: Build React application with Vite
# Stage 2: Serve static files with Nginx
# =============================================================================

# -----------------------------------------------------------------------------
# Stage 1: Build
# -----------------------------------------------------------------------------
FROM node:22-alpine AS builder

WORKDIR /app

# Install dependencies first (for better layer caching)
COPY ai_spec_frontend/package*.json ./

# Skip Cypress binary download (not needed for production build)
ENV CYPRESS_INSTALL_BINARY=0

RUN npm ci

# Copy source code
COPY ai_spec_frontend/ ./

# Build-time environment variables (passed via --build-arg)
ARG VITE_API_URL=/api
ARG VITE_ENV=production
ARG VITE_SENTRY_DSN=
ARG VITE_MAP_CENTER_LAT=42.8746
ARG VITE_MAP_CENTER_LNG=74.5698
ARG VITE_MAP_DEFAULT_ZOOM=13

# Set environment variables for Vite build
ENV VITE_API_URL=${VITE_API_URL}
ENV VITE_ENV=${VITE_ENV}
ENV VITE_SENTRY_DSN=${VITE_SENTRY_DSN}
ENV VITE_MAP_CENTER_LAT=${VITE_MAP_CENTER_LAT}
ENV VITE_MAP_CENTER_LNG=${VITE_MAP_CENTER_LNG}
ENV VITE_MAP_DEFAULT_ZOOM=${VITE_MAP_DEFAULT_ZOOM}

# Build the application
RUN npm run build

# -----------------------------------------------------------------------------
# Stage 2: Production (Nginx)
# -----------------------------------------------------------------------------
FROM nginx:1.27-alpine AS production

# Remove default nginx config
RUN rm /etc/nginx/conf.d/default.conf

# Copy custom nginx config
COPY docker/frontend/nginx.conf /etc/nginx/conf.d/default.conf

# Copy built assets from builder stage
COPY --from=builder /app/dist /usr/share/nginx/html

# Expose port 80
EXPOSE 80

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD wget --no-verbose --tries=1 --spider http://localhost:80/health || exit 1

# Run nginx in foreground
CMD ["nginx", "-g", "daemon off;"]
