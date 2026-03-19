-- ============================================================================
-- ArchiCRM Migration 0001: Auth refresh tokens
-- Phase: 0 (Auth Service — JWT refresh flow)
-- Date: 2026-03-17
-- Depends on: archCRM_migration_0000.sql
-- ============================================================================

BEGIN;

-- Добавить поля refresh-токена для JWT auth
ALTER TABLE auth_user_account
    ADD COLUMN refresh_token VARCHAR(500),
    ADD COLUMN refresh_token_expires TIMESTAMPTZ;

-- Partial index — ищем только по непустым токенам
CREATE INDEX idx_auth_user_account_refresh_token
    ON auth_user_account(refresh_token)
    WHERE refresh_token IS NOT NULL;

COMMIT;
