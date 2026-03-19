-- ============================================================================
-- ArchiCRM Migration 0003: Phase 1 — head_of_org_id for org_company
-- Date: 2026-03-17
-- Depends on: archCRM_migration_0002_seed.sql
-- Description:
--   Add head_of_org_id FK to org_company pointing to org_employee.
--   Replaces the concept of director_name string with a proper FK.
-- ============================================================================

BEGIN;

ALTER TABLE org_company
    ADD COLUMN head_of_org_id INTEGER;

ALTER TABLE org_company
    ADD CONSTRAINT fk_org_company_head_of_org
    FOREIGN KEY (head_of_org_id) REFERENCES org_employee(id)
    ON DELETE SET NULL;

CREATE INDEX idx_org_company_head_of_org_id
    ON org_company(head_of_org_id)
    WHERE head_of_org_id IS NOT NULL;

-- Seed: link company to employee #1 (Асанов — Генеральный директор)
UPDATE org_company SET head_of_org_id = 1 WHERE id = 1;

COMMIT;
