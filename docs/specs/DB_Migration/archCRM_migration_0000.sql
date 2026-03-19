-- ============================================================================
-- ArchCRM Database — PostgreSQL 16 Migration
-- ============================================================================
-- Source:    SQL Server 2008 (archcrm_db_001.sql)
-- Target:   PostgreSQL 16
-- Generated: 2026-03-16
-- ============================================================================
-- CONVERSION RULES APPLIED:
--   int IDENTITY(1,1)    → SERIAL
--   nvarchar(N)          → VARCHAR(N)      (PG = native UTF-8)
--   nvarchar(max)        → TEXT
--   bit                  → BOOLEAN
--   datetime             → TIMESTAMPTZ
--   DATE / TIME          → DATE / TIME     (unchanged)
--   decimal(p,s)         → NUMERIC(p,s)
--   Identical (UDT)      → INTEGER / SERIAL
--   CLUSTERED PK         → standard B-tree PK
--   WITH CHECK           → omitted (PG enforces FKs immediately)
--   Named DEFAULT        → inline DEFAULT
-- ============================================================================
-- ENHANCEMENTS ADDED:
--   • B-tree indexes on ALL FK columns (PG does NOT auto-index FKs)
--   • Composite indexes for multi-tenant hot paths (tenant_id + is_active)
--   • Partial indexes WHERE is_active = TRUE / is_deleted = FALSE
--   • GIN trigram indexes for ILIKE text search
--   • auto-update trigger for updated_at
--   • Prepared RLS policies for tenant isolation (commented out)
-- ============================================================================

BEGIN;

-- ════════════════════════════════════════════════════════════════════════════
-- 0. Extensions
-- ════════════════════════════════════════════════════════════════════════════

CREATE EXTENSION IF NOT EXISTS pg_trgm;  -- trigram indexes for ILIKE search


-- ════════════════════════════════════════════════════════════════════════════
-- 1. TABLES (89 tables, creation order respects FK dependencies)
-- ════════════════════════════════════════════════════════════════════════════


-- ── 🔐 Авторизация и роли (Auth) ───────────────────────────────────────────

CREATE TABLE auth_permission (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    resource VARCHAR(100) NOT NULL,
    action VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE auth_role (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_system BOOLEAN NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE auth_role_permission (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    role_id INTEGER NOT NULL,
    permission_id INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE auth_user_account (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    login VARCHAR(255) NOT NULL,
    password_hash VARCHAR(512) NOT NULL,
    email VARCHAR(255) NOT NULL,
    is_active BOOLEAN NOT NULL,
    last_login TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE auth_user_role (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    user_account_id INTEGER NOT NULL,
    role_id INTEGER NOT NULL,
    assigned_at DATE NOT NULL,
    assigned_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 📋 Договоры (Contracts) ────────────────────────────────────────────────

CREATE TABLE cont_acceptance_act (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    stage_group_id INTEGER,
    act_date DATE NOT NULL,
    act_number VARCHAR(255) NOT NULL,
    executor_signatory_id INTEGER NOT NULL,
    customer_signatory_person_id INTEGER,
    customer_signatory_org_id INTEGER,
    status_id INTEGER NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_act_deliverable (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    act_id INTEGER NOT NULL,
    item_number INTEGER NOT NULL,
    deliverable_name VARCHAR(255) NOT NULL,
    quantity INTEGER NOT NULL,
    notes VARCHAR(255) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_amendment (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    amendment_number VARCHAR(100) NOT NULL,
    amendment_date DATE NOT NULL,
    subject TEXT NOT NULL,
    new_total_amount NUMERIC(18,2),
    new_planned_end_date DATE,
    new_force_majeure_limit_days INTEGER,
    changes_description TEXT NOT NULL,
    status_id INTEGER NOT NULL,
    file_id INTEGER,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_contract (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_number VARCHAR(100) NOT NULL,
    contract_date DATE NOT NULL,
    contract_type_id INTEGER NOT NULL,
    service_template_id INTEGER NOT NULL,
    company_id INTEGER NOT NULL,
    customer_type_id INTEGER NOT NULL,
    customer_org_id INTEGER,
    customer_person_id INTEGER,
    object_id INTEGER NOT NULL,
    responsible_employee_id INTEGER NOT NULL,
    total_amount NUMERIC(18,2) NOT NULL,
    currency_id INTEGER NOT NULL,
    prepayment_percent NUMERIC(18,2) NOT NULL,
    court_id INTEGER NOT NULL,
    force_majeure_limit_days INTEGER NOT NULL,
    template_id INTEGER,
    status_id INTEGER NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_contract_status_history (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    from_status_id INTEGER NOT NULL,
    to_status_id INTEGER NOT NULL,
    comment TEXT,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_ref_act_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_ref_contract_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_ref_contract_type (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_ref_court (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    city VARCHAR(255) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_supervision (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    supervisor_id INTEGER NOT NULL,
    supervisor_specialization_id INTEGER,
    prepayment_percent NUMERIC(18,2) NOT NULL,
    force_majeure_notify_days INTEGER NOT NULL,
    force_majeure_termination_months INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cont_template (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    template_key VARCHAR(100) NOT NULL,
    contract_type_id INTEGER NOT NULL,
    html_content TEXT NOT NULL,
    version VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 👥 Контрагенты (Counterparties) ────────────────────────────────────────

CREATE TABLE cpty_org_bank_account (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    organization_id INTEGER NOT NULL,
    bank_name VARCHAR(500) NOT NULL,
    bank_account VARCHAR(500) NOT NULL,
    bik VARCHAR(100) NOT NULL,
    currency_id INTEGER NOT NULL,
    is_primary BOOLEAN NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cpty_organization (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    short_name VARCHAR(255) NOT NULL,
    legal_form_id INTEGER NOT NULL,
    address VARCHAR(500) NOT NULL,
    inn VARCHAR(100) NOT NULL,
    okpo VARCHAR(100) NOT NULL,
    director_name VARCHAR(500) NOT NULL,
    phone VARCHAR(100) NOT NULL,
    email VARCHAR(255) NOT NULL,
    is_active BOOLEAN NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cpty_person (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    last_name VARCHAR(255) NOT NULL,
    first_name VARCHAR(255) NOT NULL,
    middle_name VARCHAR(255) NOT NULL,
    patronymic_variant VARCHAR(255),
    birth_date DATE NOT NULL,
    passport_id VARCHAR(100) NOT NULL,
    passport_issued_by VARCHAR(500) NOT NULL,
    passport_issued_date DATE NOT NULL,
    inn VARCHAR(100) NOT NULL,
    phone VARCHAR(100) NOT NULL,
    email VARCHAR(255) NOT NULL,
    address VARCHAR(500) NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE cpty_ref_customer_type (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── ⚙️ Исполнение: этапы и документы (Execution) ──────────────────────────

CREATE TABLE exec_document (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    stage_item_id INTEGER NOT NULL,
    source_template_id INTEGER,
    doc_name VARCHAR(255) NOT NULL,
    doc_type_id INTEGER NOT NULL,
    doc_purpose_id INTEGER NOT NULL,
    authority_id INTEGER,
    is_mandatory BOOLEAN NOT NULL,
    has_expiry BOOLEAN NOT NULL,
    notify_days_before INTEGER,
    current_version_id INTEGER,
    sort_order INTEGER NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER,
    status_id INTEGER NOT NULL
);

CREATE TABLE exec_document_status_history (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    document_id INTEGER NOT NULL,
    version_id INTEGER,
    comment TEXT,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER,
    to_status_id INTEGER NOT NULL,
    from_status_id INTEGER NOT NULL
);

CREATE TABLE exec_document_version (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    document_id INTEGER NOT NULL,
    version_number INTEGER NOT NULL,
    doc_number VARCHAR(100),
    doc_date DATE,
    valid_from DATE,
    valid_until DATE,
    file_id INTEGER,
    change_description TEXT NOT NULL,
    change_reason TEXT,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER,
    status_id INTEGER NOT NULL
);

CREATE TABLE exec_ref_authority (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    short_name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    address VARCHAR(500),
    phone VARCHAR(100),
    email VARCHAR(255),
    contact_person VARCHAR(500),
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE exec_ref_doc_purpose (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE exec_ref_doc_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE exec_ref_doc_type (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE exec_ref_stage_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE exec_stage_group (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    source_template_id INTEGER,
    name VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    status_id INTEGER NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE exec_stage_item (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    stage_group_id INTEGER NOT NULL,
    source_template_id INTEGER,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    planned_duration_days INTEGER NOT NULL,
    planned_start DATE NOT NULL,
    planned_end DATE NOT NULL,
    actual_start DATE NOT NULL,
    actual_end DATE NOT NULL,
    status_id INTEGER NOT NULL,
    executor_id INTEGER,
    approver_id INTEGER,
    specialization_id INTEGER,
    outgoing_number VARCHAR(255),
    notes TEXT NOT NULL,
    sort_order INTEGER NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 💰 Финансы (Finance) ───────────────────────────────────────────────────

CREATE TABLE fin_invoice (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    schedule_item_id INTEGER NOT NULL,
    invoice_number VARCHAR(100) NOT NULL,
    invoice_date DATE NOT NULL,
    due_date DATE NOT NULL,
    amount NUMERIC(18,2) NOT NULL,
    currency_id INTEGER NOT NULL,
    status_id INTEGER NOT NULL,
    file_id INTEGER,
    issued_by_id INTEGER NOT NULL,
    sent_date DATE,
    is_cancelled BOOLEAN NOT NULL DEFAULT FALSE,
    cancellation_reason TEXT,
    cancelled_at TIMESTAMPTZ,
    cancelled_by INTEGER,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    notes TEXT,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_payment (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    invoice_id INTEGER,
    contract_id INTEGER NOT NULL,
    payment_date DATE NOT NULL,
    amount NUMERIC(18,2) NOT NULL,
    payment_currency_id INTEGER,
    exchange_rate NUMERIC(18,6),
    payment_method_id INTEGER NOT NULL,
    reference_number VARCHAR(100),
    file_id INTEGER,
    recorded_by_id INTEGER NOT NULL,
    is_cancelled BOOLEAN NOT NULL DEFAULT FALSE,
    cancellation_reason TEXT,
    cancelled_at TIMESTAMPTZ,
    cancelled_by INTEGER,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    notes TEXT,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_ref_amount_mode (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_ref_currency (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    code VARCHAR(100) NOT NULL,
    name VARCHAR(255) NOT NULL,
    symbol VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_ref_invoice_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_ref_payment_method (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_ref_schedule_item_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_ref_schedule_item_type (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fin_schedule_item (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    contract_id INTEGER NOT NULL,
    source_template_id INTEGER,
    item_type_id INTEGER NOT NULL,
    amount_mode_id INTEGER NOT NULL,
    amount_value NUMERIC(18,2) NOT NULL,
    computed_amount NUMERIC(18,2) NOT NULL,
    trigger_stage_group_id INTEGER,
    trigger_stage_item_id INTEGER,
    planned_date DATE,
    is_trigger_based BOOLEAN NOT NULL,
    payment_term_days INTEGER NOT NULL,
    status_id INTEGER NOT NULL,
    sort_order INTEGER NOT NULL,
    description TEXT NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 📁 Файловое хранилище (FileStorage) ────────────────────────────────────

CREATE TABLE fs_file (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    original_name VARCHAR(500) NOT NULL,
    stored_path VARCHAR(1000) NOT NULL,
    mime_type VARCHAR(100) NOT NULL,
    size_bytes INTEGER NOT NULL,
    sha256_hash VARCHAR(255),
    category_id INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE fs_file_usage (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    file_id INTEGER NOT NULL,
    document_version_id INTEGER,
    invoice_id INTEGER,
    payment_id INTEGER,
    amendment_id INTEGER,
    meeting_video_id INTEGER,
    meeting_audio_id INTEGER,
    comment_id INTEGER,
    usage_type VARCHAR(100) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER
);

CREATE TABLE fs_ref_file_category (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE language (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);


-- ── 🔔 Уведомления (Notifications) ─────────────────────────────────────────

CREATE TABLE ntf_delivery (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    notification_id INTEGER NOT NULL,
    channel_id INTEGER NOT NULL,
    status_id INTEGER NOT NULL,
    address VARCHAR(500) NOT NULL,
    error_message TEXT,
    retry_count INTEGER NOT NULL,
    sent_at TIMESTAMPTZ,
    delivered_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL
);

CREATE TABLE ntf_employee_channel (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    channel_id INTEGER NOT NULL,
    address VARCHAR(500) NOT NULL,
    is_verified BOOLEAN NOT NULL,
    is_active BOOLEAN NOT NULL,
    verified_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE ntf_employee_pref (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    event_id INTEGER NOT NULL,
    channel_id INTEGER NOT NULL,
    is_enabled BOOLEAN NOT NULL,
    is_quiet_hours BOOLEAN NOT NULL,
    quiet_from TIME,
    quiet_to TIME,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE ntf_notification (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    event_id INTEGER NOT NULL,
    priority_id INTEGER NOT NULL,
    template_id INTEGER,
    title VARCHAR(255) NOT NULL,
    body TEXT NOT NULL,
    contract_id INTEGER,
    stage_item_id INTEGER,
    document_id INTEGER,
    invoice_id INTEGER,
    task_id INTEGER,
    meeting_id INTEGER,
    is_read BOOLEAN NOT NULL,
    read_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL
);

CREATE TABLE ntf_ref_channel (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    icon VARCHAR(255),
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE ntf_ref_event (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE ntf_ref_priority (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE ntf_ref_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE ntf_template (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    event_id INTEGER NOT NULL,
    channel_id INTEGER NOT NULL,
    subject VARCHAR(255),
    body_template TEXT NOT NULL,
    language VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 🏗️ Объекты строительства (Objects) ────────────────────────────────────

CREATE TABLE obj_object (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    address VARCHAR(500) NOT NULL,
    city VARCHAR(255) NOT NULL,
    object_type_id INTEGER NOT NULL,
    status_id INTEGER NOT NULL,
    primary_customer_org_id INTEGER,
    primary_customer_person_id INTEGER,
    responsible_employee_id INTEGER,
    start_date DATE,
    planned_end_date DATE,
    description TEXT,
    latitude NUMERIC(18,6),
    longitude NUMERIC(18,6),
    is_active BOOLEAN NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE obj_ref_object_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE obj_ref_object_type (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 🏢 Организация (Organization) ──────────────────────────────────────────

CREATE TABLE org_bank_account (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    company_id INTEGER NOT NULL,
    bank_name VARCHAR(500) NOT NULL,
    bank_account VARCHAR(500) NOT NULL,
    bik VARCHAR(100) NOT NULL,
    currency_id INTEGER NOT NULL,
    is_primary BOOLEAN NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE org_company (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    short_name VARCHAR(255) NOT NULL,
    legal_form_id INTEGER NOT NULL,
    address VARCHAR(500) NOT NULL,
    inn VARCHAR(100) NOT NULL,
    okpo VARCHAR(100) NOT NULL,
    phone VARCHAR(100) NOT NULL,
    email VARCHAR(255) NOT NULL,
    logo_path VARCHAR(1000),
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE org_department (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    company_id INTEGER NOT NULL,
    parent_id INTEGER,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    head_employee_id INTEGER,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE org_employee (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    company_id INTEGER NOT NULL,
    department_id INTEGER,
    position_id INTEGER NOT NULL,
    user_account_id INTEGER,
    last_name VARCHAR(255) NOT NULL,
    first_name VARCHAR(255) NOT NULL,
    middle_name VARCHAR(255) NOT NULL,
    phone VARCHAR(100) NOT NULL,
    email VARCHAR(255) NOT NULL,
    hire_date DATE NOT NULL,
    dismiss_date DATE,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER,
    idphoto INTEGER
);

CREATE TABLE org_employee_specialization (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    specialization_id INTEGER NOT NULL,
    is_primary BOOLEAN NOT NULL,
    certificate_series VARCHAR(100),
    certificate_number VARCHAR(100),
    certificate_issued DATE,
    certificate_expires DATE,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE org_ref_employee_position (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE org_ref_legal_form (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE org_ref_specialization (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 🔧 Legacy: подсистема шаблонов документов ──────────────────────────────

CREATE TABLE s_dbms (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_documenttempaltetype (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_documenttemplate (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    iddocumenttype INTEGER,
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_documenttemplatetranslation (
    id SERIAL PRIMARY KEY,
    iddocumenttemplate INTEGER NOT NULL,
    idlanguage INTEGER NOT NULL,
    template VARCHAR(20),
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_placeholdergroup (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_placeholdergroupsmtm (
    id SERIAL PRIMARY KEY,
    idtypeplaceholder INTEGER,
    idplaceholder INTEGER,
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_placeholdertemplate (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    idquery INTEGER NOT NULL,
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_queriesdocumenttemplate (
    id SERIAL PRIMARY KEY,
    idquery INTEGER,
    iddocumenttemplate INTEGER,
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_query (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    query VARCHAR(20),
    idquerytype INTEGER NOT NULL,
    iddbms INTEGER NOT NULL,
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);

CREATE TABLE s_querytype (
    name VARCHAR(20),
    id SERIAL PRIMARY KEY,
    description VARCHAR(20),
    code VARCHAR(20),
    created_by SERIAL,
    updated_by SERIAL,
    created_at TIMESTAMPTZ,
    updated_at TIMESTAMPTZ
);


-- ── ⚙️ Системные (System) ─────────────────────────────────────────────────

CREATE TABLE sys_audit_log (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    user_id INTEGER,
    entity_table VARCHAR(255) NOT NULL,
    entity_id INTEGER NOT NULL,
    action VARCHAR(100) NOT NULL,
    old_values TEXT,
    new_values TEXT,
    ip_address VARCHAR(45),
    user_agent VARCHAR(500),
    created_at TIMESTAMPTZ NOT NULL
);

CREATE TABLE sys_tenant (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    domain VARCHAR(255),
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL
);


-- ── ✅ Задачи и совещания (Tasks) ──────────────────────────────────────────

CREATE TABLE task_assignee (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    task_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    is_responsible BOOLEAN NOT NULL,
    assigned_at TIMESTAMPTZ NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_comment (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    task_id INTEGER NOT NULL,
    author_id INTEGER NOT NULL,
    body TEXT NOT NULL,
    meeting_id INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_comment_file (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    comment_id INTEGER NOT NULL,
    file_id INTEGER NOT NULL,
    sort_order INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_meeting (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    meeting_type_id INTEGER NOT NULL,
    title VARCHAR(255) NOT NULL,
    meeting_date DATE NOT NULL,
    meeting_time TIME,
    duration_minutes INTEGER,
    zoom_meeting_id VARCHAR(100),
    zoom_join_url VARCHAR(1000),
    zoom_password VARCHAR(512),
    video_file_id INTEGER,
    audio_file_id INTEGER,
    notes TEXT,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_ref_meeting_type (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_ref_task_priority (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_ref_task_status (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    color VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_status_history (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    task_id INTEGER NOT NULL,
    from_status_id INTEGER NOT NULL,
    to_status_id INTEGER NOT NULL,
    comment TEXT,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE task_task (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    title VARCHAR(255) NOT NULL,
    description TEXT,
    object_id INTEGER,
    contract_id INTEGER,
    stage_item_id INTEGER,
    meeting_id INTEGER,
    status_id INTEGER NOT NULL,
    priority_id INTEGER NOT NULL,
    deadline DATE,
    notify_days_before INTEGER,
    status_note TEXT,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMPTZ,
    deleted_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── 📝 Шаблоны услуг (Templates) ───────────────────────────────────────────

CREATE TABLE tmpl_payment_schedule (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    service_template_id INTEGER NOT NULL,
    item_type_id INTEGER NOT NULL,
    amount_mode_id INTEGER NOT NULL,
    amount_value NUMERIC(18,2) NOT NULL,
    trigger_stage_group_id INTEGER,
    trigger_stage_item_id INTEGER,
    offset_days_from_contract INTEGER,
    payment_term_days INTEGER NOT NULL,
    sort_order INTEGER NOT NULL,
    description TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE tmpl_required_doc (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    stage_item_template_id INTEGER NOT NULL,
    doc_name VARCHAR(255) NOT NULL,
    doc_type_id INTEGER NOT NULL,
    doc_purpose_id INTEGER NOT NULL,
    authority_id INTEGER,
    is_mandatory BOOLEAN NOT NULL,
    has_expiry BOOLEAN NOT NULL,
    default_notify_days INTEGER,
    sort_order INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE tmpl_service (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    contract_type_id INTEGER NOT NULL,
    description TEXT NOT NULL,
    is_active BOOLEAN NOT NULL,
    sort_order INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE tmpl_stage_group (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    service_template_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    sort_order INTEGER NOT NULL,
    description TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);

CREATE TABLE tmpl_stage_item (
    id SERIAL PRIMARY KEY,
    tenant_id INTEGER NOT NULL,
    stage_group_template_id INTEGER NOT NULL,
    name VARCHAR(255) NOT NULL,
    code VARCHAR(100) NOT NULL,
    planned_duration_days INTEGER NOT NULL,
    offset_days INTEGER NOT NULL,
    offset_reference VARCHAR(255) NOT NULL,
    specialization_id INTEGER NOT NULL,
    sort_order INTEGER NOT NULL,
    description TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    created_by INTEGER,
    updated_at TIMESTAMPTZ NOT NULL,
    updated_by INTEGER
);


-- ── Unique Constraints ─────────────────────────────────────────────────

ALTER TABLE auth_user_account ADD CONSTRAINT uq_auth_user_account_tenant_login UNIQUE (tenant_id,login);


-- ════════════════════════════════════════════════════════════════════════════
-- 2. FOREIGN KEYS (405 constraints)
--    Separated from CREATE TABLE to handle circular references
--    (org_department ↔ org_employee, etc.)
-- ════════════════════════════════════════════════════════════════════════════


-- auth_permission
ALTER TABLE auth_permission ADD CONSTRAINT fk_auth_permission_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE auth_permission ADD CONSTRAINT fk_auth_permission_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);

-- auth_role
ALTER TABLE auth_role ADD CONSTRAINT fk_auth_role_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE auth_role ADD CONSTRAINT fk_auth_role_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE auth_role ADD CONSTRAINT fk_auth_role_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- auth_role_permission
ALTER TABLE auth_role_permission ADD CONSTRAINT fk_auth_role_permission_role_id_auth_role FOREIGN KEY (role_id) REFERENCES auth_role(id);
ALTER TABLE auth_role_permission ADD CONSTRAINT fk_auth_role_permission_permission_id_auth_permission FOREIGN KEY (permission_id) REFERENCES auth_permission(id);
ALTER TABLE auth_role_permission ADD CONSTRAINT fk_auth_role_permission_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE auth_role_permission ADD CONSTRAINT fk_auth_role_permission_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE auth_role_permission ADD CONSTRAINT fk_auth_role_permission_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- auth_user_account
ALTER TABLE auth_user_account ADD CONSTRAINT fk_auth_user_account_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE auth_user_account ADD CONSTRAINT fk_auth_user_account_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE auth_user_account ADD CONSTRAINT fk_auth_user_account_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- auth_user_role
ALTER TABLE auth_user_role ADD CONSTRAINT fk_auth_user_role_user_account_id_auth_user_account FOREIGN KEY (user_account_id) REFERENCES auth_user_account(id);
ALTER TABLE auth_user_role ADD CONSTRAINT fk_auth_user_role_role_id_auth_role FOREIGN KEY (role_id) REFERENCES auth_role(id);
ALTER TABLE auth_user_role ADD CONSTRAINT fk_auth_user_role_assigned_by_org_employee FOREIGN KEY (assigned_by) REFERENCES org_employee(id);
ALTER TABLE auth_user_role ADD CONSTRAINT fk_auth_user_role_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE auth_user_role ADD CONSTRAINT fk_auth_user_role_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE auth_user_role ADD CONSTRAINT fk_auth_user_role_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_acceptance_act
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_stage_group_id_exec_stage_group FOREIGN KEY (stage_group_id) REFERENCES exec_stage_group(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_executor_signatory_id_org_employee FOREIGN KEY (executor_signatory_id) REFERENCES org_employee(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_customer_signatory_person_id_cpty_person FOREIGN KEY (customer_signatory_person_id) REFERENCES cpty_person(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_customer_signatory_org_id_cpty_organization FOREIGN KEY (customer_signatory_org_id) REFERENCES cpty_organization(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_status_id_cont_ref_act_status FOREIGN KEY (status_id) REFERENCES cont_ref_act_status(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_acceptance_act ADD CONSTRAINT fk_cont_acceptance_act_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_act_deliverable
ALTER TABLE cont_act_deliverable ADD CONSTRAINT fk_cont_act_deliverable_act_id_cont_acceptance_act FOREIGN KEY (act_id) REFERENCES cont_acceptance_act(id);
ALTER TABLE cont_act_deliverable ADD CONSTRAINT fk_cont_act_deliverable_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_act_deliverable ADD CONSTRAINT fk_cont_act_deliverable_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_act_deliverable ADD CONSTRAINT fk_cont_act_deliverable_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_amendment
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_status_id_cont_ref_contract_status FOREIGN KEY (status_id) REFERENCES cont_ref_contract_status(id);
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_file_id_fs_file FOREIGN KEY (file_id) REFERENCES fs_file(id);
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_amendment ADD CONSTRAINT fk_cont_amendment_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_contract
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_contract_type_id_cont_ref_contract_type FOREIGN KEY (contract_type_id) REFERENCES cont_ref_contract_type(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_service_template_id_tmpl_service FOREIGN KEY (service_template_id) REFERENCES tmpl_service(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_company_id_org_company FOREIGN KEY (company_id) REFERENCES org_company(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_customer_type_id_cpty_ref_customer_type FOREIGN KEY (customer_type_id) REFERENCES cpty_ref_customer_type(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_customer_org_id_cpty_organization FOREIGN KEY (customer_org_id) REFERENCES cpty_organization(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_customer_person_id_cpty_person FOREIGN KEY (customer_person_id) REFERENCES cpty_person(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_object_id_obj_object FOREIGN KEY (object_id) REFERENCES obj_object(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_responsible_employee_id_org_employee FOREIGN KEY (responsible_employee_id) REFERENCES org_employee(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_currency_id_fin_ref_currency FOREIGN KEY (currency_id) REFERENCES fin_ref_currency(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_court_id_cont_ref_court FOREIGN KEY (court_id) REFERENCES cont_ref_court(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_template_id_cont_template FOREIGN KEY (template_id) REFERENCES cont_template(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_status_id_cont_ref_contract_status FOREIGN KEY (status_id) REFERENCES cont_ref_contract_status(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_contract ADD CONSTRAINT fk_cont_contract_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_contract_status_history
ALTER TABLE cont_contract_status_history ADD CONSTRAINT fk_cont_contract_status_history_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE cont_contract_status_history ADD CONSTRAINT fk_cont_contract_status_history_from_status_id_cont_ref_contract_status FOREIGN KEY (from_status_id) REFERENCES cont_ref_contract_status(id);
ALTER TABLE cont_contract_status_history ADD CONSTRAINT fk_cont_contract_status_history_to_status_id_cont_ref_contract_status FOREIGN KEY (to_status_id) REFERENCES cont_ref_contract_status(id);
ALTER TABLE cont_contract_status_history ADD CONSTRAINT fk_cont_contract_status_history_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_contract_status_history ADD CONSTRAINT fk_cont_contract_status_history_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_contract_status_history ADD CONSTRAINT fk_cont_contract_status_history_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_ref_act_status
ALTER TABLE cont_ref_act_status ADD CONSTRAINT fk_cont_ref_act_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_act_status ADD CONSTRAINT fk_cont_ref_act_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_act_status ADD CONSTRAINT fk_cont_ref_act_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_ref_contract_status
ALTER TABLE cont_ref_contract_status ADD CONSTRAINT fk_cont_ref_contract_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_contract_status ADD CONSTRAINT fk_cont_ref_contract_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_contract_status ADD CONSTRAINT fk_cont_ref_contract_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_ref_contract_type
ALTER TABLE cont_ref_contract_type ADD CONSTRAINT fk_cont_ref_contract_type_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_contract_type ADD CONSTRAINT fk_cont_ref_contract_type_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_contract_type ADD CONSTRAINT fk_cont_ref_contract_type_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_ref_court
ALTER TABLE cont_ref_court ADD CONSTRAINT fk_cont_ref_court_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_court ADD CONSTRAINT fk_cont_ref_court_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_ref_court ADD CONSTRAINT fk_cont_ref_court_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_supervision
ALTER TABLE cont_supervision ADD CONSTRAINT fk_cont_supervision_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE cont_supervision ADD CONSTRAINT fk_cont_supervision_supervisor_id_org_employee FOREIGN KEY (supervisor_id) REFERENCES org_employee(id);
ALTER TABLE cont_supervision ADD CONSTRAINT fk_cont_supervision_supervisor_specialization_id_org_employee_specialization FOREIGN KEY (supervisor_specialization_id) REFERENCES org_employee_specialization(id);
ALTER TABLE cont_supervision ADD CONSTRAINT fk_cont_supervision_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_supervision ADD CONSTRAINT fk_cont_supervision_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_supervision ADD CONSTRAINT fk_cont_supervision_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cont_template
ALTER TABLE cont_template ADD CONSTRAINT fk_cont_template_contract_type_id_cont_ref_contract_type FOREIGN KEY (contract_type_id) REFERENCES cont_ref_contract_type(id);
ALTER TABLE cont_template ADD CONSTRAINT fk_cont_template_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cont_template ADD CONSTRAINT fk_cont_template_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cont_template ADD CONSTRAINT fk_cont_template_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cpty_org_bank_account
ALTER TABLE cpty_org_bank_account ADD CONSTRAINT fk_cpty_org_bank_account_organization_id_cpty_organization FOREIGN KEY (organization_id) REFERENCES cpty_organization(id);
ALTER TABLE cpty_org_bank_account ADD CONSTRAINT fk_cpty_org_bank_account_currency_id_fin_ref_currency FOREIGN KEY (currency_id) REFERENCES fin_ref_currency(id);
ALTER TABLE cpty_org_bank_account ADD CONSTRAINT fk_cpty_org_bank_account_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cpty_org_bank_account ADD CONSTRAINT fk_cpty_org_bank_account_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cpty_org_bank_account ADD CONSTRAINT fk_cpty_org_bank_account_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cpty_organization
ALTER TABLE cpty_organization ADD CONSTRAINT fk_cpty_organization_legal_form_id_org_ref_legal_form FOREIGN KEY (legal_form_id) REFERENCES org_ref_legal_form(id);
ALTER TABLE cpty_organization ADD CONSTRAINT fk_cpty_organization_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE cpty_organization ADD CONSTRAINT fk_cpty_organization_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cpty_organization ADD CONSTRAINT fk_cpty_organization_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cpty_organization ADD CONSTRAINT fk_cpty_organization_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cpty_person
ALTER TABLE cpty_person ADD CONSTRAINT fk_cpty_person_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE cpty_person ADD CONSTRAINT fk_cpty_person_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cpty_person ADD CONSTRAINT fk_cpty_person_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cpty_person ADD CONSTRAINT fk_cpty_person_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- cpty_ref_customer_type
ALTER TABLE cpty_ref_customer_type ADD CONSTRAINT fk_cpty_ref_customer_type_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE cpty_ref_customer_type ADD CONSTRAINT fk_cpty_ref_customer_type_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE cpty_ref_customer_type ADD CONSTRAINT fk_cpty_ref_customer_type_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- exec_document
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_stage_item_id_exec_stage_item FOREIGN KEY (stage_item_id) REFERENCES exec_stage_item(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_source_template_id_tmpl_required_doc FOREIGN KEY (source_template_id) REFERENCES tmpl_required_doc(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_doc_type_id_exec_ref_doc_type FOREIGN KEY (doc_type_id) REFERENCES exec_ref_doc_type(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_doc_purpose_id_exec_ref_doc_purpose FOREIGN KEY (doc_purpose_id) REFERENCES exec_ref_doc_purpose(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_authority_id_exec_ref_authority FOREIGN KEY (authority_id) REFERENCES exec_ref_authority(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_current_version_id_exec_document_version FOREIGN KEY (current_version_id) REFERENCES exec_document_version(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_document ADD CONSTRAINT fk_exec_document_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);
ALTER TABLE exec_document ADD CONSTRAINT r_471 FOREIGN KEY (status_id) REFERENCES exec_ref_doc_status(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- exec_document_status_history
ALTER TABLE exec_document_status_history ADD CONSTRAINT fk_exec_document_status_history_document_id_exec_document FOREIGN KEY (document_id) REFERENCES exec_document(id);
ALTER TABLE exec_document_status_history ADD CONSTRAINT fk_exec_document_status_history_version_id_exec_document_version FOREIGN KEY (version_id) REFERENCES exec_document_version(id);
ALTER TABLE exec_document_status_history ADD CONSTRAINT fk_exec_document_status_history_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_document_status_history ADD CONSTRAINT fk_exec_document_status_history_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_document_status_history ADD CONSTRAINT fk_exec_document_status_history_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);
ALTER TABLE exec_document_status_history ADD CONSTRAINT r_469 FOREIGN KEY (to_status_id) REFERENCES exec_ref_doc_status(id) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE exec_document_status_history ADD CONSTRAINT r_470 FOREIGN KEY (from_status_id) REFERENCES exec_ref_doc_status(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- exec_document_version
ALTER TABLE exec_document_version ADD CONSTRAINT fk_exec_document_version_document_id_exec_document FOREIGN KEY (document_id) REFERENCES exec_document(id);
ALTER TABLE exec_document_version ADD CONSTRAINT fk_exec_document_version_file_id_fs_file FOREIGN KEY (file_id) REFERENCES fs_file(id);
ALTER TABLE exec_document_version ADD CONSTRAINT fk_exec_document_version_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_document_version ADD CONSTRAINT fk_exec_document_version_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_document_version ADD CONSTRAINT fk_exec_document_version_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);
ALTER TABLE exec_document_version ADD CONSTRAINT r_468 FOREIGN KEY (status_id) REFERENCES exec_ref_doc_status(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- exec_ref_authority
ALTER TABLE exec_ref_authority ADD CONSTRAINT fk_exec_ref_authority_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_authority ADD CONSTRAINT fk_exec_ref_authority_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_authority ADD CONSTRAINT fk_exec_ref_authority_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- exec_ref_doc_purpose
ALTER TABLE exec_ref_doc_purpose ADD CONSTRAINT fk_exec_ref_doc_purpose_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_doc_purpose ADD CONSTRAINT fk_exec_ref_doc_purpose_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_doc_purpose ADD CONSTRAINT fk_exec_ref_doc_purpose_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- exec_ref_doc_type
ALTER TABLE exec_ref_doc_type ADD CONSTRAINT fk_exec_ref_doc_type_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_doc_type ADD CONSTRAINT fk_exec_ref_doc_type_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_doc_type ADD CONSTRAINT fk_exec_ref_doc_type_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- exec_ref_stage_status
ALTER TABLE exec_ref_stage_status ADD CONSTRAINT fk_exec_ref_stage_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_stage_status ADD CONSTRAINT fk_exec_ref_stage_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_ref_stage_status ADD CONSTRAINT fk_exec_ref_stage_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- exec_stage_group
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_source_template_id_tmpl_stage_group FOREIGN KEY (source_template_id) REFERENCES tmpl_stage_group(id);
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_status_id_exec_ref_stage_status FOREIGN KEY (status_id) REFERENCES exec_ref_stage_status(id);
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_stage_group ADD CONSTRAINT fk_exec_stage_group_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- exec_stage_item
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_stage_group_id_exec_stage_group FOREIGN KEY (stage_group_id) REFERENCES exec_stage_group(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_source_template_id_tmpl_stage_item FOREIGN KEY (source_template_id) REFERENCES tmpl_stage_item(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_status_id_exec_ref_stage_status FOREIGN KEY (status_id) REFERENCES exec_ref_stage_status(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_executor_id_org_employee FOREIGN KEY (executor_id) REFERENCES org_employee(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_approver_id_org_employee FOREIGN KEY (approver_id) REFERENCES org_employee(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_specialization_id_org_ref_specialization FOREIGN KEY (specialization_id) REFERENCES org_ref_specialization(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE exec_stage_item ADD CONSTRAINT fk_exec_stage_item_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_invoice
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_schedule_item_id_fin_schedule_item FOREIGN KEY (schedule_item_id) REFERENCES fin_schedule_item(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_currency_id_fin_ref_currency FOREIGN KEY (currency_id) REFERENCES fin_ref_currency(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_status_id_fin_ref_invoice_status FOREIGN KEY (status_id) REFERENCES fin_ref_invoice_status(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_file_id_fs_file FOREIGN KEY (file_id) REFERENCES fs_file(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_issued_by_id_org_employee FOREIGN KEY (issued_by_id) REFERENCES org_employee(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_cancelled_by_org_employee FOREIGN KEY (cancelled_by) REFERENCES org_employee(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_invoice ADD CONSTRAINT fk_fin_invoice_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_payment
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_invoice_id_fin_invoice FOREIGN KEY (invoice_id) REFERENCES fin_invoice(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_payment_currency_id_fin_ref_currency FOREIGN KEY (payment_currency_id) REFERENCES fin_ref_currency(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_payment_method_id_fin_ref_payment_method FOREIGN KEY (payment_method_id) REFERENCES fin_ref_payment_method(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_file_id_fs_file FOREIGN KEY (file_id) REFERENCES fs_file(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_recorded_by_id_org_employee FOREIGN KEY (recorded_by_id) REFERENCES org_employee(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_cancelled_by_org_employee FOREIGN KEY (cancelled_by) REFERENCES org_employee(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_payment ADD CONSTRAINT fk_fin_payment_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_ref_amount_mode
ALTER TABLE fin_ref_amount_mode ADD CONSTRAINT fk_fin_ref_amount_mode_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_amount_mode ADD CONSTRAINT fk_fin_ref_amount_mode_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_amount_mode ADD CONSTRAINT fk_fin_ref_amount_mode_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_ref_currency
ALTER TABLE fin_ref_currency ADD CONSTRAINT fk_fin_ref_currency_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_currency ADD CONSTRAINT fk_fin_ref_currency_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_currency ADD CONSTRAINT fk_fin_ref_currency_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_ref_invoice_status
ALTER TABLE fin_ref_invoice_status ADD CONSTRAINT fk_fin_ref_invoice_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_invoice_status ADD CONSTRAINT fk_fin_ref_invoice_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_invoice_status ADD CONSTRAINT fk_fin_ref_invoice_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_ref_payment_method
ALTER TABLE fin_ref_payment_method ADD CONSTRAINT fk_fin_ref_payment_method_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_payment_method ADD CONSTRAINT fk_fin_ref_payment_method_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_payment_method ADD CONSTRAINT fk_fin_ref_payment_method_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_ref_schedule_item_status
ALTER TABLE fin_ref_schedule_item_status ADD CONSTRAINT fk_fin_ref_schedule_item_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_schedule_item_status ADD CONSTRAINT fk_fin_ref_schedule_item_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_schedule_item_status ADD CONSTRAINT fk_fin_ref_schedule_item_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_ref_schedule_item_type
ALTER TABLE fin_ref_schedule_item_type ADD CONSTRAINT fk_fin_ref_schedule_item_type_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_schedule_item_type ADD CONSTRAINT fk_fin_ref_schedule_item_type_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_ref_schedule_item_type ADD CONSTRAINT fk_fin_ref_schedule_item_type_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fin_schedule_item
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_source_template_id_tmpl_payment_schedule FOREIGN KEY (source_template_id) REFERENCES tmpl_payment_schedule(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_item_type_id_fin_ref_schedule_item_type FOREIGN KEY (item_type_id) REFERENCES fin_ref_schedule_item_type(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_amount_mode_id_fin_ref_amount_mode FOREIGN KEY (amount_mode_id) REFERENCES fin_ref_amount_mode(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_trigger_stage_group_id_exec_stage_group FOREIGN KEY (trigger_stage_group_id) REFERENCES exec_stage_group(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_trigger_stage_item_id_exec_stage_item FOREIGN KEY (trigger_stage_item_id) REFERENCES exec_stage_item(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_status_id_fin_ref_schedule_item_status FOREIGN KEY (status_id) REFERENCES fin_ref_schedule_item_status(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fin_schedule_item ADD CONSTRAINT fk_fin_schedule_item_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fs_file
ALTER TABLE fs_file ADD CONSTRAINT fk_fs_file_category_id_fs_ref_file_category FOREIGN KEY (category_id) REFERENCES fs_ref_file_category(id);
ALTER TABLE fs_file ADD CONSTRAINT fk_fs_file_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fs_file ADD CONSTRAINT fk_fs_file_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fs_file ADD CONSTRAINT fk_fs_file_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fs_file_usage
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_file_id_fs_file FOREIGN KEY (file_id) REFERENCES fs_file(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_document_version_id_exec_document_version FOREIGN KEY (document_version_id) REFERENCES exec_document_version(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_invoice_id_fin_invoice FOREIGN KEY (invoice_id) REFERENCES fin_invoice(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_payment_id_fin_payment FOREIGN KEY (payment_id) REFERENCES fin_payment(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_amendment_id_cont_amendment FOREIGN KEY (amendment_id) REFERENCES cont_amendment(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_meeting_video_id_task_meeting FOREIGN KEY (meeting_video_id) REFERENCES task_meeting(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_meeting_audio_id_task_meeting FOREIGN KEY (meeting_audio_id) REFERENCES task_meeting(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_comment_id_task_comment FOREIGN KEY (comment_id) REFERENCES task_comment(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fs_file_usage ADD CONSTRAINT fk_fs_file_usage_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- fs_ref_file_category
ALTER TABLE fs_ref_file_category ADD CONSTRAINT fk_fs_ref_file_category_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE fs_ref_file_category ADD CONSTRAINT fk_fs_ref_file_category_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE fs_ref_file_category ADD CONSTRAINT fk_fs_ref_file_category_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_delivery
ALTER TABLE ntf_delivery ADD CONSTRAINT fk_ntf_delivery_notification_id_ntf_notification FOREIGN KEY (notification_id) REFERENCES ntf_notification(id);
ALTER TABLE ntf_delivery ADD CONSTRAINT fk_ntf_delivery_channel_id_ntf_ref_channel FOREIGN KEY (channel_id) REFERENCES ntf_ref_channel(id);
ALTER TABLE ntf_delivery ADD CONSTRAINT fk_ntf_delivery_status_id_ntf_ref_status FOREIGN KEY (status_id) REFERENCES ntf_ref_status(id);
ALTER TABLE ntf_delivery ADD CONSTRAINT fk_ntf_delivery_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_employee_channel
ALTER TABLE ntf_employee_channel ADD CONSTRAINT fk_ntf_employee_channel_employee_id_org_employee FOREIGN KEY (employee_id) REFERENCES org_employee(id);
ALTER TABLE ntf_employee_channel ADD CONSTRAINT fk_ntf_employee_channel_channel_id_ntf_ref_channel FOREIGN KEY (channel_id) REFERENCES ntf_ref_channel(id);
ALTER TABLE ntf_employee_channel ADD CONSTRAINT fk_ntf_employee_channel_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_employee_channel ADD CONSTRAINT fk_ntf_employee_channel_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_employee_channel ADD CONSTRAINT fk_ntf_employee_channel_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_employee_pref
ALTER TABLE ntf_employee_pref ADD CONSTRAINT fk_ntf_employee_pref_employee_id_org_employee FOREIGN KEY (employee_id) REFERENCES org_employee(id);
ALTER TABLE ntf_employee_pref ADD CONSTRAINT fk_ntf_employee_pref_event_id_ntf_ref_event FOREIGN KEY (event_id) REFERENCES ntf_ref_event(id);
ALTER TABLE ntf_employee_pref ADD CONSTRAINT fk_ntf_employee_pref_channel_id_ntf_ref_channel FOREIGN KEY (channel_id) REFERENCES ntf_ref_channel(id);
ALTER TABLE ntf_employee_pref ADD CONSTRAINT fk_ntf_employee_pref_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_employee_pref ADD CONSTRAINT fk_ntf_employee_pref_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_employee_pref ADD CONSTRAINT fk_ntf_employee_pref_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_notification
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_employee_id_org_employee FOREIGN KEY (employee_id) REFERENCES org_employee(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_event_id_ntf_ref_event FOREIGN KEY (event_id) REFERENCES ntf_ref_event(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_priority_id_ntf_ref_priority FOREIGN KEY (priority_id) REFERENCES ntf_ref_priority(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_template_id_ntf_template FOREIGN KEY (template_id) REFERENCES ntf_template(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_stage_item_id_exec_stage_item FOREIGN KEY (stage_item_id) REFERENCES exec_stage_item(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_document_id_exec_document FOREIGN KEY (document_id) REFERENCES exec_document(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_invoice_id_fin_invoice FOREIGN KEY (invoice_id) REFERENCES fin_invoice(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_task_id_task_task FOREIGN KEY (task_id) REFERENCES task_task(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_meeting_id_task_meeting FOREIGN KEY (meeting_id) REFERENCES task_meeting(id);
ALTER TABLE ntf_notification ADD CONSTRAINT fk_ntf_notification_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_ref_channel
ALTER TABLE ntf_ref_channel ADD CONSTRAINT fk_ntf_ref_channel_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_channel ADD CONSTRAINT fk_ntf_ref_channel_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_channel ADD CONSTRAINT fk_ntf_ref_channel_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_ref_event
ALTER TABLE ntf_ref_event ADD CONSTRAINT fk_ntf_ref_event_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_event ADD CONSTRAINT fk_ntf_ref_event_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_event ADD CONSTRAINT fk_ntf_ref_event_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_ref_priority
ALTER TABLE ntf_ref_priority ADD CONSTRAINT fk_ntf_ref_priority_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_priority ADD CONSTRAINT fk_ntf_ref_priority_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_priority ADD CONSTRAINT fk_ntf_ref_priority_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_ref_status
ALTER TABLE ntf_ref_status ADD CONSTRAINT fk_ntf_ref_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_status ADD CONSTRAINT fk_ntf_ref_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_ref_status ADD CONSTRAINT fk_ntf_ref_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- ntf_template
ALTER TABLE ntf_template ADD CONSTRAINT fk_ntf_template_event_id_ntf_ref_event FOREIGN KEY (event_id) REFERENCES ntf_ref_event(id);
ALTER TABLE ntf_template ADD CONSTRAINT fk_ntf_template_channel_id_ntf_ref_channel FOREIGN KEY (channel_id) REFERENCES ntf_ref_channel(id);
ALTER TABLE ntf_template ADD CONSTRAINT fk_ntf_template_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE ntf_template ADD CONSTRAINT fk_ntf_template_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE ntf_template ADD CONSTRAINT fk_ntf_template_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- obj_object
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_object_type_id_obj_ref_object_type FOREIGN KEY (object_type_id) REFERENCES obj_ref_object_type(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_status_id_obj_ref_object_status FOREIGN KEY (status_id) REFERENCES obj_ref_object_status(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_primary_customer_org_id_cpty_organization FOREIGN KEY (primary_customer_org_id) REFERENCES cpty_organization(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_primary_customer_person_id_cpty_person FOREIGN KEY (primary_customer_person_id) REFERENCES cpty_person(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_responsible_employee_id_org_employee FOREIGN KEY (responsible_employee_id) REFERENCES org_employee(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE obj_object ADD CONSTRAINT fk_obj_object_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- obj_ref_object_status
ALTER TABLE obj_ref_object_status ADD CONSTRAINT fk_obj_ref_object_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE obj_ref_object_status ADD CONSTRAINT fk_obj_ref_object_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE obj_ref_object_status ADD CONSTRAINT fk_obj_ref_object_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- obj_ref_object_type
ALTER TABLE obj_ref_object_type ADD CONSTRAINT fk_obj_ref_object_type_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE obj_ref_object_type ADD CONSTRAINT fk_obj_ref_object_type_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE obj_ref_object_type ADD CONSTRAINT fk_obj_ref_object_type_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_bank_account
ALTER TABLE org_bank_account ADD CONSTRAINT fk_org_bank_account_company_id_org_company FOREIGN KEY (company_id) REFERENCES org_company(id);
ALTER TABLE org_bank_account ADD CONSTRAINT fk_org_bank_account_currency_id_fin_ref_currency FOREIGN KEY (currency_id) REFERENCES fin_ref_currency(id);
ALTER TABLE org_bank_account ADD CONSTRAINT fk_org_bank_account_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_bank_account ADD CONSTRAINT fk_org_bank_account_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_bank_account ADD CONSTRAINT fk_org_bank_account_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_company
ALTER TABLE org_company ADD CONSTRAINT fk_org_company_legal_form_id_org_ref_legal_form FOREIGN KEY (legal_form_id) REFERENCES org_ref_legal_form(id);
ALTER TABLE org_company ADD CONSTRAINT fk_org_company_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_company ADD CONSTRAINT fk_org_company_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_company ADD CONSTRAINT fk_org_company_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_department
ALTER TABLE org_department ADD CONSTRAINT fk_org_department_company_id_org_company FOREIGN KEY (company_id) REFERENCES org_company(id);
ALTER TABLE org_department ADD CONSTRAINT fk_org_department_parent_id_org_department FOREIGN KEY (parent_id) REFERENCES org_department(id);
ALTER TABLE org_department ADD CONSTRAINT fk_org_department_head_employee_id_org_employee FOREIGN KEY (head_employee_id) REFERENCES org_employee(id);
ALTER TABLE org_department ADD CONSTRAINT fk_org_department_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_department ADD CONSTRAINT fk_org_department_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_department ADD CONSTRAINT fk_org_department_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_employee
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_company_id_org_company FOREIGN KEY (company_id) REFERENCES org_company(id);
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_department_id_org_department FOREIGN KEY (department_id) REFERENCES org_department(id);
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_position_id_org_ref_employee_position FOREIGN KEY (position_id) REFERENCES org_ref_employee_position(id);
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_user_account_id_auth_user_account FOREIGN KEY (user_account_id) REFERENCES auth_user_account(id);
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_employee ADD CONSTRAINT fk_org_employee_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);
ALTER TABLE org_employee ADD CONSTRAINT r_472 FOREIGN KEY (idphoto) REFERENCES fs_file(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- org_employee_specialization
ALTER TABLE org_employee_specialization ADD CONSTRAINT fk_org_employee_specialization_employee_id_org_employee FOREIGN KEY (employee_id) REFERENCES org_employee(id);
ALTER TABLE org_employee_specialization ADD CONSTRAINT fk_org_employee_specialization_specialization_id_org_ref_specialization FOREIGN KEY (specialization_id) REFERENCES org_ref_specialization(id);
ALTER TABLE org_employee_specialization ADD CONSTRAINT fk_org_employee_specialization_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_employee_specialization ADD CONSTRAINT fk_org_employee_specialization_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_employee_specialization ADD CONSTRAINT fk_org_employee_specialization_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_ref_employee_position
ALTER TABLE org_ref_employee_position ADD CONSTRAINT fk_org_ref_employee_position_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_ref_employee_position ADD CONSTRAINT fk_org_ref_employee_position_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_ref_employee_position ADD CONSTRAINT fk_org_ref_employee_position_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_ref_legal_form
ALTER TABLE org_ref_legal_form ADD CONSTRAINT fk_org_ref_legal_form_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_ref_legal_form ADD CONSTRAINT fk_org_ref_legal_form_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_ref_legal_form ADD CONSTRAINT fk_org_ref_legal_form_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- org_ref_specialization
ALTER TABLE org_ref_specialization ADD CONSTRAINT fk_org_ref_specialization_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE org_ref_specialization ADD CONSTRAINT fk_org_ref_specialization_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE org_ref_specialization ADD CONSTRAINT fk_org_ref_specialization_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- s_documenttemplate
ALTER TABLE s_documenttemplate ADD CONSTRAINT r_784 FOREIGN KEY (iddocumenttype) REFERENCES s_documenttempaltetype(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- s_documenttemplatetranslation
ALTER TABLE s_documenttemplatetranslation ADD CONSTRAINT r_785 FOREIGN KEY (iddocumenttemplate) REFERENCES s_documenttemplate(id) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE s_documenttemplatetranslation ADD CONSTRAINT r_786 FOREIGN KEY (idlanguage) REFERENCES language(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- s_placeholdergroupsmtm
ALTER TABLE s_placeholdergroupsmtm ADD CONSTRAINT r_782 FOREIGN KEY (idtypeplaceholder) REFERENCES s_placeholdergroup(id) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE s_placeholdergroupsmtm ADD CONSTRAINT r_783 FOREIGN KEY (idplaceholder) REFERENCES s_querytype(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- s_placeholdertemplate
ALTER TABLE s_placeholdertemplate ADD CONSTRAINT r_781 FOREIGN KEY (idquery) REFERENCES s_query(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- s_queriesdocumenttemplate
ALTER TABLE s_queriesdocumenttemplate ADD CONSTRAINT r_787 FOREIGN KEY (idquery) REFERENCES s_query(id) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE s_queriesdocumenttemplate ADD CONSTRAINT r_788 FOREIGN KEY (iddocumenttemplate) REFERENCES s_documenttemplatetranslation(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- s_query
ALTER TABLE s_query ADD CONSTRAINT r_779 FOREIGN KEY (idquerytype) REFERENCES s_dbms(id) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE s_query ADD CONSTRAINT r_780 FOREIGN KEY (iddbms) REFERENCES s_querytype(id) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- sys_audit_log
ALTER TABLE sys_audit_log ADD CONSTRAINT fk_sys_audit_log_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);
ALTER TABLE sys_audit_log ADD CONSTRAINT fk_sys_audit_log_user_id_auth_user_account FOREIGN KEY (user_id) REFERENCES auth_user_account(id);

-- task_assignee
ALTER TABLE task_assignee ADD CONSTRAINT fk_task_assignee_task_id_task_task FOREIGN KEY (task_id) REFERENCES task_task(id);
ALTER TABLE task_assignee ADD CONSTRAINT fk_task_assignee_employee_id_org_employee FOREIGN KEY (employee_id) REFERENCES org_employee(id);
ALTER TABLE task_assignee ADD CONSTRAINT fk_task_assignee_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_assignee ADD CONSTRAINT fk_task_assignee_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_assignee ADD CONSTRAINT fk_task_assignee_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_comment
ALTER TABLE task_comment ADD CONSTRAINT fk_task_comment_task_id_task_task FOREIGN KEY (task_id) REFERENCES task_task(id);
ALTER TABLE task_comment ADD CONSTRAINT fk_task_comment_author_id_org_employee FOREIGN KEY (author_id) REFERENCES org_employee(id);
ALTER TABLE task_comment ADD CONSTRAINT fk_task_comment_meeting_id_task_meeting FOREIGN KEY (meeting_id) REFERENCES task_meeting(id);
ALTER TABLE task_comment ADD CONSTRAINT fk_task_comment_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_comment ADD CONSTRAINT fk_task_comment_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_comment ADD CONSTRAINT fk_task_comment_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_comment_file
ALTER TABLE task_comment_file ADD CONSTRAINT fk_task_comment_file_comment_id_task_comment FOREIGN KEY (comment_id) REFERENCES task_comment(id);
ALTER TABLE task_comment_file ADD CONSTRAINT fk_task_comment_file_file_id_fs_file FOREIGN KEY (file_id) REFERENCES fs_file(id);
ALTER TABLE task_comment_file ADD CONSTRAINT fk_task_comment_file_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_comment_file ADD CONSTRAINT fk_task_comment_file_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_comment_file ADD CONSTRAINT fk_task_comment_file_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_meeting
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_meeting_type_id_task_ref_meeting_type FOREIGN KEY (meeting_type_id) REFERENCES task_ref_meeting_type(id);
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_video_file_id_fs_file FOREIGN KEY (video_file_id) REFERENCES fs_file(id);
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_audio_file_id_fs_file FOREIGN KEY (audio_file_id) REFERENCES fs_file(id);
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_meeting ADD CONSTRAINT fk_task_meeting_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_ref_meeting_type
ALTER TABLE task_ref_meeting_type ADD CONSTRAINT fk_task_ref_meeting_type_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_ref_meeting_type ADD CONSTRAINT fk_task_ref_meeting_type_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_ref_meeting_type ADD CONSTRAINT fk_task_ref_meeting_type_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_ref_task_priority
ALTER TABLE task_ref_task_priority ADD CONSTRAINT fk_task_ref_task_priority_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_ref_task_priority ADD CONSTRAINT fk_task_ref_task_priority_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_ref_task_priority ADD CONSTRAINT fk_task_ref_task_priority_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_ref_task_status
ALTER TABLE task_ref_task_status ADD CONSTRAINT fk_task_ref_task_status_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_ref_task_status ADD CONSTRAINT fk_task_ref_task_status_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_ref_task_status ADD CONSTRAINT fk_task_ref_task_status_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_status_history
ALTER TABLE task_status_history ADD CONSTRAINT fk_task_status_history_task_id_task_task FOREIGN KEY (task_id) REFERENCES task_task(id);
ALTER TABLE task_status_history ADD CONSTRAINT fk_task_status_history_from_status_id_task_ref_task_status FOREIGN KEY (from_status_id) REFERENCES task_ref_task_status(id);
ALTER TABLE task_status_history ADD CONSTRAINT fk_task_status_history_to_status_id_task_ref_task_status FOREIGN KEY (to_status_id) REFERENCES task_ref_task_status(id);
ALTER TABLE task_status_history ADD CONSTRAINT fk_task_status_history_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_status_history ADD CONSTRAINT fk_task_status_history_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_status_history ADD CONSTRAINT fk_task_status_history_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- task_task
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_object_id_obj_object FOREIGN KEY (object_id) REFERENCES obj_object(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_contract_id_cont_contract FOREIGN KEY (contract_id) REFERENCES cont_contract(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_stage_item_id_exec_stage_item FOREIGN KEY (stage_item_id) REFERENCES exec_stage_item(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_meeting_id_task_meeting FOREIGN KEY (meeting_id) REFERENCES task_meeting(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_status_id_task_ref_task_status FOREIGN KEY (status_id) REFERENCES task_ref_task_status(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_priority_id_task_ref_task_priority FOREIGN KEY (priority_id) REFERENCES task_ref_task_priority(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_deleted_by_org_employee FOREIGN KEY (deleted_by) REFERENCES org_employee(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE task_task ADD CONSTRAINT fk_task_task_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- tmpl_payment_schedule
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_service_template_id_tmpl_service FOREIGN KEY (service_template_id) REFERENCES tmpl_service(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_item_type_id_fin_ref_schedule_item_type FOREIGN KEY (item_type_id) REFERENCES fin_ref_schedule_item_type(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_amount_mode_id_fin_ref_amount_mode FOREIGN KEY (amount_mode_id) REFERENCES fin_ref_amount_mode(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_trigger_stage_group_id_tmpl_stage_group FOREIGN KEY (trigger_stage_group_id) REFERENCES tmpl_stage_group(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_trigger_stage_item_id_tmpl_stage_item FOREIGN KEY (trigger_stage_item_id) REFERENCES tmpl_stage_item(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_payment_schedule ADD CONSTRAINT fk_tmpl_payment_schedule_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- tmpl_required_doc
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_stage_item_template_id_tmpl_stage_item FOREIGN KEY (stage_item_template_id) REFERENCES tmpl_stage_item(id);
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_doc_type_id_exec_ref_doc_type FOREIGN KEY (doc_type_id) REFERENCES exec_ref_doc_type(id);
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_doc_purpose_id_exec_ref_doc_purpose FOREIGN KEY (doc_purpose_id) REFERENCES exec_ref_doc_purpose(id);
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_authority_id_exec_ref_authority FOREIGN KEY (authority_id) REFERENCES exec_ref_authority(id);
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_required_doc ADD CONSTRAINT fk_tmpl_required_doc_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- tmpl_service
ALTER TABLE tmpl_service ADD CONSTRAINT fk_tmpl_service_contract_type_id_cont_ref_contract_type FOREIGN KEY (contract_type_id) REFERENCES cont_ref_contract_type(id);
ALTER TABLE tmpl_service ADD CONSTRAINT fk_tmpl_service_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_service ADD CONSTRAINT fk_tmpl_service_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_service ADD CONSTRAINT fk_tmpl_service_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- tmpl_stage_group
ALTER TABLE tmpl_stage_group ADD CONSTRAINT fk_tmpl_stage_group_service_template_id_tmpl_service FOREIGN KEY (service_template_id) REFERENCES tmpl_service(id);
ALTER TABLE tmpl_stage_group ADD CONSTRAINT fk_tmpl_stage_group_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_stage_group ADD CONSTRAINT fk_tmpl_stage_group_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_stage_group ADD CONSTRAINT fk_tmpl_stage_group_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);

-- tmpl_stage_item
ALTER TABLE tmpl_stage_item ADD CONSTRAINT fk_tmpl_stage_item_stage_group_template_id_tmpl_stage_group FOREIGN KEY (stage_group_template_id) REFERENCES tmpl_stage_group(id);
ALTER TABLE tmpl_stage_item ADD CONSTRAINT fk_tmpl_stage_item_specialization_id_org_ref_specialization FOREIGN KEY (specialization_id) REFERENCES org_ref_specialization(id);
ALTER TABLE tmpl_stage_item ADD CONSTRAINT fk_tmpl_stage_item_created_by_org_employee FOREIGN KEY (created_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_stage_item ADD CONSTRAINT fk_tmpl_stage_item_updated_by_org_employee FOREIGN KEY (updated_by) REFERENCES org_employee(id);
ALTER TABLE tmpl_stage_item ADD CONSTRAINT fk_tmpl_stage_item_tenant_id_sys_tenant FOREIGN KEY (tenant_id) REFERENCES sys_tenant(id);


-- ════════════════════════════════════════════════════════════════════════════
-- 3. PERFORMANCE INDEXES
-- ════════════════════════════════════════════════════════════════════════════
-- Strategy:
--   (a) B-tree on every FK column (PG does NOT auto-index FK columns)
--   (b) Composite: tenant_id + is_active for multi-tenant filter
--   (c) Partial indexes WHERE is_deleted = FALSE for soft-delete tables
--   (d) GIN trigram for name/title search with ILIKE
--   (e) Specialized: date ranges, status lookups, audit log
-- ────────────────────────────────────────────────────────────────────────────

-- ── 3a. FK Column Indexes ──────────────────────────────────────────────

CREATE INDEX IF NOT EXISTS idx_auth_permission_created_by ON auth_permission (created_by);
CREATE INDEX IF NOT EXISTS idx_auth_permission_updated_by ON auth_permission (updated_by);
CREATE INDEX IF NOT EXISTS idx_auth_role_created_by ON auth_role (created_by);
CREATE INDEX IF NOT EXISTS idx_auth_role_tenant_id ON auth_role (tenant_id);
CREATE INDEX IF NOT EXISTS idx_auth_role_updated_by ON auth_role (updated_by);
CREATE INDEX IF NOT EXISTS idx_auth_role_permission_created_by ON auth_role_permission (created_by);
CREATE INDEX IF NOT EXISTS idx_auth_role_permission_permission_id ON auth_role_permission (permission_id);
CREATE INDEX IF NOT EXISTS idx_auth_role_permission_role_id ON auth_role_permission (role_id);
CREATE INDEX IF NOT EXISTS idx_auth_role_permission_tenant_id ON auth_role_permission (tenant_id);
CREATE INDEX IF NOT EXISTS idx_auth_role_permission_updated_by ON auth_role_permission (updated_by);
CREATE INDEX IF NOT EXISTS idx_auth_user_account_created_by ON auth_user_account (created_by);
CREATE INDEX IF NOT EXISTS idx_auth_user_account_tenant_id ON auth_user_account (tenant_id);
CREATE INDEX IF NOT EXISTS idx_auth_user_account_updated_by ON auth_user_account (updated_by);
CREATE INDEX IF NOT EXISTS idx_auth_user_role_assigned_by ON auth_user_role (assigned_by);
CREATE INDEX IF NOT EXISTS idx_auth_user_role_created_by ON auth_user_role (created_by);
CREATE INDEX IF NOT EXISTS idx_auth_user_role_role_id ON auth_user_role (role_id);
CREATE INDEX IF NOT EXISTS idx_auth_user_role_tenant_id ON auth_user_role (tenant_id);
CREATE INDEX IF NOT EXISTS idx_auth_user_role_updated_by ON auth_user_role (updated_by);
CREATE INDEX IF NOT EXISTS idx_auth_user_role_user_account_id ON auth_user_role (user_account_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_contract_id ON cont_acceptance_act (contract_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_created_by ON cont_acceptance_act (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_customer_signatory_org_id ON cont_acceptance_act (customer_signatory_org_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_customer_signatory_person_id ON cont_acceptance_act (customer_signatory_person_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_deleted_by ON cont_acceptance_act (deleted_by);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_executor_signatory_id ON cont_acceptance_act (executor_signatory_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_stage_group_id ON cont_acceptance_act (stage_group_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_status_id ON cont_acceptance_act (status_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_tenant_id ON cont_acceptance_act (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_updated_by ON cont_acceptance_act (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_act_deliverable_act_id ON cont_act_deliverable (act_id);
CREATE INDEX IF NOT EXISTS idx_cont_act_deliverable_created_by ON cont_act_deliverable (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_act_deliverable_tenant_id ON cont_act_deliverable (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_act_deliverable_updated_by ON cont_act_deliverable (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_contract_id ON cont_amendment (contract_id);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_created_by ON cont_amendment (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_deleted_by ON cont_amendment (deleted_by);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_file_id ON cont_amendment (file_id);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_status_id ON cont_amendment (status_id);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_tenant_id ON cont_amendment (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_amendment_updated_by ON cont_amendment (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_contract_company_id ON cont_contract (company_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_contract_type_id ON cont_contract (contract_type_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_court_id ON cont_contract (court_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_created_by ON cont_contract (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_contract_currency_id ON cont_contract (currency_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_customer_org_id ON cont_contract (customer_org_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_customer_person_id ON cont_contract (customer_person_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_customer_type_id ON cont_contract (customer_type_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_deleted_by ON cont_contract (deleted_by);
CREATE INDEX IF NOT EXISTS idx_cont_contract_object_id ON cont_contract (object_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_responsible_employee_id ON cont_contract (responsible_employee_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_service_template_id ON cont_contract (service_template_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_id ON cont_contract (status_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_template_id ON cont_contract (template_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_tenant_id ON cont_contract (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_updated_by ON cont_contract (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_contract_id ON cont_contract_status_history (contract_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_created_by ON cont_contract_status_history (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_from_status_id ON cont_contract_status_history (from_status_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_tenant_id ON cont_contract_status_history (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_to_status_id ON cont_contract_status_history (to_status_id);
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_updated_by ON cont_contract_status_history (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_act_status_created_by ON cont_ref_act_status (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_act_status_tenant_id ON cont_ref_act_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_ref_act_status_updated_by ON cont_ref_act_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_status_created_by ON cont_ref_contract_status (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_status_tenant_id ON cont_ref_contract_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_status_updated_by ON cont_ref_contract_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_type_created_by ON cont_ref_contract_type (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_type_tenant_id ON cont_ref_contract_type (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_type_updated_by ON cont_ref_contract_type (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_court_created_by ON cont_ref_court (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_ref_court_tenant_id ON cont_ref_court (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_ref_court_updated_by ON cont_ref_court (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_supervision_contract_id ON cont_supervision (contract_id);
CREATE INDEX IF NOT EXISTS idx_cont_supervision_created_by ON cont_supervision (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_supervision_supervisor_id ON cont_supervision (supervisor_id);
CREATE INDEX IF NOT EXISTS idx_cont_supervision_supervisor_specialization_id ON cont_supervision (supervisor_specialization_id);
CREATE INDEX IF NOT EXISTS idx_cont_supervision_tenant_id ON cont_supervision (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_supervision_updated_by ON cont_supervision (updated_by);
CREATE INDEX IF NOT EXISTS idx_cont_template_contract_type_id ON cont_template (contract_type_id);
CREATE INDEX IF NOT EXISTS idx_cont_template_created_by ON cont_template (created_by);
CREATE INDEX IF NOT EXISTS idx_cont_template_tenant_id ON cont_template (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cont_template_updated_by ON cont_template (updated_by);
CREATE INDEX IF NOT EXISTS idx_cpty_org_bank_account_created_by ON cpty_org_bank_account (created_by);
CREATE INDEX IF NOT EXISTS idx_cpty_org_bank_account_currency_id ON cpty_org_bank_account (currency_id);
CREATE INDEX IF NOT EXISTS idx_cpty_org_bank_account_organization_id ON cpty_org_bank_account (organization_id);
CREATE INDEX IF NOT EXISTS idx_cpty_org_bank_account_tenant_id ON cpty_org_bank_account (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cpty_org_bank_account_updated_by ON cpty_org_bank_account (updated_by);
CREATE INDEX IF NOT EXISTS idx_cpty_organization_created_by ON cpty_organization (created_by);
CREATE INDEX IF NOT EXISTS idx_cpty_organization_deleted_by ON cpty_organization (deleted_by);
CREATE INDEX IF NOT EXISTS idx_cpty_organization_legal_form_id ON cpty_organization (legal_form_id);
CREATE INDEX IF NOT EXISTS idx_cpty_organization_tenant_id ON cpty_organization (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cpty_organization_updated_by ON cpty_organization (updated_by);
CREATE INDEX IF NOT EXISTS idx_cpty_person_created_by ON cpty_person (created_by);
CREATE INDEX IF NOT EXISTS idx_cpty_person_deleted_by ON cpty_person (deleted_by);
CREATE INDEX IF NOT EXISTS idx_cpty_person_tenant_id ON cpty_person (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cpty_person_updated_by ON cpty_person (updated_by);
CREATE INDEX IF NOT EXISTS idx_cpty_ref_customer_type_created_by ON cpty_ref_customer_type (created_by);
CREATE INDEX IF NOT EXISTS idx_cpty_ref_customer_type_tenant_id ON cpty_ref_customer_type (tenant_id);
CREATE INDEX IF NOT EXISTS idx_cpty_ref_customer_type_updated_by ON cpty_ref_customer_type (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_authority_id ON exec_document (authority_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_created_by ON exec_document (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_current_version_id ON exec_document (current_version_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_deleted_by ON exec_document (deleted_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_doc_purpose_id ON exec_document (doc_purpose_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_doc_type_id ON exec_document (doc_type_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_source_template_id ON exec_document (source_template_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_stage_item_id ON exec_document (stage_item_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_id ON exec_document (status_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_tenant_id ON exec_document (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_updated_by ON exec_document (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_created_by ON exec_document_status_history (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_document_id ON exec_document_status_history (document_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_from_status_id ON exec_document_status_history (from_status_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_tenant_id ON exec_document_status_history (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_to_status_id ON exec_document_status_history (to_status_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_updated_by ON exec_document_status_history (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_version_id ON exec_document_status_history (version_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_version_created_by ON exec_document_version (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_document_version_document_id ON exec_document_version (document_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_version_file_id ON exec_document_version (file_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_version_status_id ON exec_document_version (status_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_version_tenant_id ON exec_document_version (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_document_version_updated_by ON exec_document_version (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_authority_created_by ON exec_ref_authority (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_authority_tenant_id ON exec_ref_authority (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_ref_authority_updated_by ON exec_ref_authority (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_purpose_created_by ON exec_ref_doc_purpose (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_purpose_tenant_id ON exec_ref_doc_purpose (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_purpose_updated_by ON exec_ref_doc_purpose (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_type_created_by ON exec_ref_doc_type (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_type_tenant_id ON exec_ref_doc_type (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_type_updated_by ON exec_ref_doc_type (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_stage_status_created_by ON exec_ref_stage_status (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_ref_stage_status_tenant_id ON exec_ref_stage_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_ref_stage_status_updated_by ON exec_ref_stage_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_contract_id ON exec_stage_group (contract_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_created_by ON exec_stage_group (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_deleted_by ON exec_stage_group (deleted_by);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_source_template_id ON exec_stage_group (source_template_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_status_id ON exec_stage_group (status_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_tenant_id ON exec_stage_group (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_updated_by ON exec_stage_group (updated_by);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_approver_id ON exec_stage_item (approver_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_created_by ON exec_stage_item (created_by);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_deleted_by ON exec_stage_item (deleted_by);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_executor_id ON exec_stage_item (executor_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_source_template_id ON exec_stage_item (source_template_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_specialization_id ON exec_stage_item (specialization_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_stage_group_id ON exec_stage_item (stage_group_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_status_id ON exec_stage_item (status_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_tenant_id ON exec_stage_item (tenant_id);
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_updated_by ON exec_stage_item (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_cancelled_by ON fin_invoice (cancelled_by);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_contract_id ON fin_invoice (contract_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_created_by ON fin_invoice (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_currency_id ON fin_invoice (currency_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_deleted_by ON fin_invoice (deleted_by);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_file_id ON fin_invoice (file_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_issued_by_id ON fin_invoice (issued_by_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_schedule_item_id ON fin_invoice (schedule_item_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_status_id ON fin_invoice (status_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_tenant_id ON fin_invoice (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_invoice_updated_by ON fin_invoice (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_payment_cancelled_by ON fin_payment (cancelled_by);
CREATE INDEX IF NOT EXISTS idx_fin_payment_contract_id ON fin_payment (contract_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_created_by ON fin_payment (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_payment_deleted_by ON fin_payment (deleted_by);
CREATE INDEX IF NOT EXISTS idx_fin_payment_file_id ON fin_payment (file_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_invoice_id ON fin_payment (invoice_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_payment_currency_id ON fin_payment (payment_currency_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_payment_method_id ON fin_payment (payment_method_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_recorded_by_id ON fin_payment (recorded_by_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_tenant_id ON fin_payment (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_payment_updated_by ON fin_payment (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_amount_mode_created_by ON fin_ref_amount_mode (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_amount_mode_tenant_id ON fin_ref_amount_mode (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_ref_amount_mode_updated_by ON fin_ref_amount_mode (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_currency_created_by ON fin_ref_currency (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_currency_tenant_id ON fin_ref_currency (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_ref_currency_updated_by ON fin_ref_currency (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_invoice_status_created_by ON fin_ref_invoice_status (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_invoice_status_tenant_id ON fin_ref_invoice_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_ref_invoice_status_updated_by ON fin_ref_invoice_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_payment_method_created_by ON fin_ref_payment_method (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_payment_method_tenant_id ON fin_ref_payment_method (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_ref_payment_method_updated_by ON fin_ref_payment_method (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_status_created_by ON fin_ref_schedule_item_status (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_status_tenant_id ON fin_ref_schedule_item_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_status_updated_by ON fin_ref_schedule_item_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_type_created_by ON fin_ref_schedule_item_type (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_type_tenant_id ON fin_ref_schedule_item_type (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_type_updated_by ON fin_ref_schedule_item_type (updated_by);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_amount_mode_id ON fin_schedule_item (amount_mode_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_contract_id ON fin_schedule_item (contract_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_created_by ON fin_schedule_item (created_by);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_deleted_by ON fin_schedule_item (deleted_by);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_item_type_id ON fin_schedule_item (item_type_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_source_template_id ON fin_schedule_item (source_template_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_status_id ON fin_schedule_item (status_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_tenant_id ON fin_schedule_item (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_trigger_stage_group_id ON fin_schedule_item (trigger_stage_group_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_trigger_stage_item_id ON fin_schedule_item (trigger_stage_item_id);
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_updated_by ON fin_schedule_item (updated_by);
CREATE INDEX IF NOT EXISTS idx_fs_file_category_id ON fs_file (category_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_created_by ON fs_file (created_by);
CREATE INDEX IF NOT EXISTS idx_fs_file_tenant_id ON fs_file (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_updated_by ON fs_file (updated_by);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_amendment_id ON fs_file_usage (amendment_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_comment_id ON fs_file_usage (comment_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_created_by ON fs_file_usage (created_by);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_document_version_id ON fs_file_usage (document_version_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_file_id ON fs_file_usage (file_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_invoice_id ON fs_file_usage (invoice_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_meeting_audio_id ON fs_file_usage (meeting_audio_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_meeting_video_id ON fs_file_usage (meeting_video_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_payment_id ON fs_file_usage (payment_id);
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_tenant_id ON fs_file_usage (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fs_ref_file_category_created_by ON fs_ref_file_category (created_by);
CREATE INDEX IF NOT EXISTS idx_fs_ref_file_category_tenant_id ON fs_ref_file_category (tenant_id);
CREATE INDEX IF NOT EXISTS idx_fs_ref_file_category_updated_by ON fs_ref_file_category (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_delivery_channel_id ON ntf_delivery (channel_id);
CREATE INDEX IF NOT EXISTS idx_ntf_delivery_notification_id ON ntf_delivery (notification_id);
CREATE INDEX IF NOT EXISTS idx_ntf_delivery_status_id ON ntf_delivery (status_id);
CREATE INDEX IF NOT EXISTS idx_ntf_delivery_tenant_id ON ntf_delivery (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_channel_channel_id ON ntf_employee_channel (channel_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_channel_created_by ON ntf_employee_channel (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_channel_employee_id ON ntf_employee_channel (employee_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_channel_tenant_id ON ntf_employee_channel (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_channel_updated_by ON ntf_employee_channel (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_pref_channel_id ON ntf_employee_pref (channel_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_pref_created_by ON ntf_employee_pref (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_pref_employee_id ON ntf_employee_pref (employee_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_pref_event_id ON ntf_employee_pref (event_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_pref_tenant_id ON ntf_employee_pref (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_employee_pref_updated_by ON ntf_employee_pref (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_contract_id ON ntf_notification (contract_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_document_id ON ntf_notification (document_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_employee_id ON ntf_notification (employee_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_event_id ON ntf_notification (event_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_invoice_id ON ntf_notification (invoice_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_meeting_id ON ntf_notification (meeting_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_priority_id ON ntf_notification (priority_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_stage_item_id ON ntf_notification (stage_item_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_task_id ON ntf_notification (task_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_template_id ON ntf_notification (template_id);
CREATE INDEX IF NOT EXISTS idx_ntf_notification_tenant_id ON ntf_notification (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_channel_created_by ON ntf_ref_channel (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_channel_tenant_id ON ntf_ref_channel (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_channel_updated_by ON ntf_ref_channel (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_event_created_by ON ntf_ref_event (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_event_tenant_id ON ntf_ref_event (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_event_updated_by ON ntf_ref_event (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_priority_created_by ON ntf_ref_priority (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_priority_tenant_id ON ntf_ref_priority (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_priority_updated_by ON ntf_ref_priority (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_status_created_by ON ntf_ref_status (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_status_tenant_id ON ntf_ref_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_ref_status_updated_by ON ntf_ref_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_ntf_template_channel_id ON ntf_template (channel_id);
CREATE INDEX IF NOT EXISTS idx_ntf_template_created_by ON ntf_template (created_by);
CREATE INDEX IF NOT EXISTS idx_ntf_template_event_id ON ntf_template (event_id);
CREATE INDEX IF NOT EXISTS idx_ntf_template_tenant_id ON ntf_template (tenant_id);
CREATE INDEX IF NOT EXISTS idx_ntf_template_updated_by ON ntf_template (updated_by);
CREATE INDEX IF NOT EXISTS idx_obj_object_created_by ON obj_object (created_by);
CREATE INDEX IF NOT EXISTS idx_obj_object_deleted_by ON obj_object (deleted_by);
CREATE INDEX IF NOT EXISTS idx_obj_object_object_type_id ON obj_object (object_type_id);
CREATE INDEX IF NOT EXISTS idx_obj_object_primary_customer_org_id ON obj_object (primary_customer_org_id);
CREATE INDEX IF NOT EXISTS idx_obj_object_primary_customer_person_id ON obj_object (primary_customer_person_id);
CREATE INDEX IF NOT EXISTS idx_obj_object_responsible_employee_id ON obj_object (responsible_employee_id);
CREATE INDEX IF NOT EXISTS idx_obj_object_status_id ON obj_object (status_id);
CREATE INDEX IF NOT EXISTS idx_obj_object_tenant_id ON obj_object (tenant_id);
CREATE INDEX IF NOT EXISTS idx_obj_object_updated_by ON obj_object (updated_by);
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_status_created_by ON obj_ref_object_status (created_by);
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_status_tenant_id ON obj_ref_object_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_status_updated_by ON obj_ref_object_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_type_created_by ON obj_ref_object_type (created_by);
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_type_tenant_id ON obj_ref_object_type (tenant_id);
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_type_updated_by ON obj_ref_object_type (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_bank_account_company_id ON org_bank_account (company_id);
CREATE INDEX IF NOT EXISTS idx_org_bank_account_created_by ON org_bank_account (created_by);
CREATE INDEX IF NOT EXISTS idx_org_bank_account_currency_id ON org_bank_account (currency_id);
CREATE INDEX IF NOT EXISTS idx_org_bank_account_tenant_id ON org_bank_account (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_bank_account_updated_by ON org_bank_account (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_company_created_by ON org_company (created_by);
CREATE INDEX IF NOT EXISTS idx_org_company_legal_form_id ON org_company (legal_form_id);
CREATE INDEX IF NOT EXISTS idx_org_company_tenant_id ON org_company (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_company_updated_by ON org_company (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_department_company_id ON org_department (company_id);
CREATE INDEX IF NOT EXISTS idx_org_department_created_by ON org_department (created_by);
CREATE INDEX IF NOT EXISTS idx_org_department_head_employee_id ON org_department (head_employee_id);
CREATE INDEX IF NOT EXISTS idx_org_department_parent_id ON org_department (parent_id);
CREATE INDEX IF NOT EXISTS idx_org_department_tenant_id ON org_department (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_department_updated_by ON org_department (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_employee_company_id ON org_employee (company_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_created_by ON org_employee (created_by);
CREATE INDEX IF NOT EXISTS idx_org_employee_department_id ON org_employee (department_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_idphoto ON org_employee (idphoto);
CREATE INDEX IF NOT EXISTS idx_org_employee_position_id ON org_employee (position_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_tenant_id ON org_employee (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_updated_by ON org_employee (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_employee_user_account_id ON org_employee (user_account_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_specialization_created_by ON org_employee_specialization (created_by);
CREATE INDEX IF NOT EXISTS idx_org_employee_specialization_employee_id ON org_employee_specialization (employee_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_specialization_specialization_id ON org_employee_specialization (specialization_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_specialization_tenant_id ON org_employee_specialization (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_employee_specialization_updated_by ON org_employee_specialization (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_ref_employee_position_created_by ON org_ref_employee_position (created_by);
CREATE INDEX IF NOT EXISTS idx_org_ref_employee_position_tenant_id ON org_ref_employee_position (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_ref_employee_position_updated_by ON org_ref_employee_position (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_ref_legal_form_created_by ON org_ref_legal_form (created_by);
CREATE INDEX IF NOT EXISTS idx_org_ref_legal_form_tenant_id ON org_ref_legal_form (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_ref_legal_form_updated_by ON org_ref_legal_form (updated_by);
CREATE INDEX IF NOT EXISTS idx_org_ref_specialization_created_by ON org_ref_specialization (created_by);
CREATE INDEX IF NOT EXISTS idx_org_ref_specialization_tenant_id ON org_ref_specialization (tenant_id);
CREATE INDEX IF NOT EXISTS idx_org_ref_specialization_updated_by ON org_ref_specialization (updated_by);
CREATE INDEX IF NOT EXISTS idx_s_documenttemplate_iddocumenttype ON s_documenttemplate (iddocumenttype);
CREATE INDEX IF NOT EXISTS idx_s_documenttemplatetranslation_iddocumenttemplate ON s_documenttemplatetranslation (iddocumenttemplate);
CREATE INDEX IF NOT EXISTS idx_s_documenttemplatetranslation_idlanguage ON s_documenttemplatetranslation (idlanguage);
CREATE INDEX IF NOT EXISTS idx_s_placeholdergroupsmtm_idplaceholder ON s_placeholdergroupsmtm (idplaceholder);
CREATE INDEX IF NOT EXISTS idx_s_placeholdergroupsmtm_idtypeplaceholder ON s_placeholdergroupsmtm (idtypeplaceholder);
CREATE INDEX IF NOT EXISTS idx_s_placeholdertemplate_idquery ON s_placeholdertemplate (idquery);
CREATE INDEX IF NOT EXISTS idx_s_queriesdocumenttemplate_iddocumenttemplate ON s_queriesdocumenttemplate (iddocumenttemplate);
CREATE INDEX IF NOT EXISTS idx_s_queriesdocumenttemplate_idquery ON s_queriesdocumenttemplate (idquery);
CREATE INDEX IF NOT EXISTS idx_s_query_iddbms ON s_query (iddbms);
CREATE INDEX IF NOT EXISTS idx_s_query_idquerytype ON s_query (idquerytype);
CREATE INDEX IF NOT EXISTS idx_sys_audit_log_tenant_id ON sys_audit_log (tenant_id);
CREATE INDEX IF NOT EXISTS idx_sys_audit_log_user_id ON sys_audit_log (user_id);
CREATE INDEX IF NOT EXISTS idx_task_assignee_created_by ON task_assignee (created_by);
CREATE INDEX IF NOT EXISTS idx_task_assignee_employee_id ON task_assignee (employee_id);
CREATE INDEX IF NOT EXISTS idx_task_assignee_task_id ON task_assignee (task_id);
CREATE INDEX IF NOT EXISTS idx_task_assignee_tenant_id ON task_assignee (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_assignee_updated_by ON task_assignee (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_comment_author_id ON task_comment (author_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_created_by ON task_comment (created_by);
CREATE INDEX IF NOT EXISTS idx_task_comment_meeting_id ON task_comment (meeting_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_task_id ON task_comment (task_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_tenant_id ON task_comment (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_updated_by ON task_comment (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_comment_file_comment_id ON task_comment_file (comment_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_file_created_by ON task_comment_file (created_by);
CREATE INDEX IF NOT EXISTS idx_task_comment_file_file_id ON task_comment_file (file_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_file_tenant_id ON task_comment_file (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_comment_file_updated_by ON task_comment_file (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_meeting_audio_file_id ON task_meeting (audio_file_id);
CREATE INDEX IF NOT EXISTS idx_task_meeting_created_by ON task_meeting (created_by);
CREATE INDEX IF NOT EXISTS idx_task_meeting_deleted_by ON task_meeting (deleted_by);
CREATE INDEX IF NOT EXISTS idx_task_meeting_meeting_type_id ON task_meeting (meeting_type_id);
CREATE INDEX IF NOT EXISTS idx_task_meeting_tenant_id ON task_meeting (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_meeting_updated_by ON task_meeting (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_meeting_video_file_id ON task_meeting (video_file_id);
CREATE INDEX IF NOT EXISTS idx_task_ref_meeting_type_created_by ON task_ref_meeting_type (created_by);
CREATE INDEX IF NOT EXISTS idx_task_ref_meeting_type_tenant_id ON task_ref_meeting_type (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_ref_meeting_type_updated_by ON task_ref_meeting_type (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_ref_task_priority_created_by ON task_ref_task_priority (created_by);
CREATE INDEX IF NOT EXISTS idx_task_ref_task_priority_tenant_id ON task_ref_task_priority (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_ref_task_priority_updated_by ON task_ref_task_priority (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_ref_task_status_created_by ON task_ref_task_status (created_by);
CREATE INDEX IF NOT EXISTS idx_task_ref_task_status_tenant_id ON task_ref_task_status (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_ref_task_status_updated_by ON task_ref_task_status (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_status_history_created_by ON task_status_history (created_by);
CREATE INDEX IF NOT EXISTS idx_task_status_history_from_status_id ON task_status_history (from_status_id);
CREATE INDEX IF NOT EXISTS idx_task_status_history_task_id ON task_status_history (task_id);
CREATE INDEX IF NOT EXISTS idx_task_status_history_tenant_id ON task_status_history (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_status_history_to_status_id ON task_status_history (to_status_id);
CREATE INDEX IF NOT EXISTS idx_task_status_history_updated_by ON task_status_history (updated_by);
CREATE INDEX IF NOT EXISTS idx_task_task_contract_id ON task_task (contract_id);
CREATE INDEX IF NOT EXISTS idx_task_task_created_by ON task_task (created_by);
CREATE INDEX IF NOT EXISTS idx_task_task_deleted_by ON task_task (deleted_by);
CREATE INDEX IF NOT EXISTS idx_task_task_meeting_id ON task_task (meeting_id);
CREATE INDEX IF NOT EXISTS idx_task_task_object_id ON task_task (object_id);
CREATE INDEX IF NOT EXISTS idx_task_task_priority_id ON task_task (priority_id);
CREATE INDEX IF NOT EXISTS idx_task_task_stage_item_id ON task_task (stage_item_id);
CREATE INDEX IF NOT EXISTS idx_task_task_status_id ON task_task (status_id);
CREATE INDEX IF NOT EXISTS idx_task_task_tenant_id ON task_task (tenant_id);
CREATE INDEX IF NOT EXISTS idx_task_task_updated_by ON task_task (updated_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_amount_mode_id ON tmpl_payment_schedule (amount_mode_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_created_by ON tmpl_payment_schedule (created_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_item_type_id ON tmpl_payment_schedule (item_type_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_service_template_id ON tmpl_payment_schedule (service_template_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_tenant_id ON tmpl_payment_schedule (tenant_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_trigger_stage_group_id ON tmpl_payment_schedule (trigger_stage_group_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_trigger_stage_item_id ON tmpl_payment_schedule (trigger_stage_item_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_updated_by ON tmpl_payment_schedule (updated_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_authority_id ON tmpl_required_doc (authority_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_created_by ON tmpl_required_doc (created_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_doc_purpose_id ON tmpl_required_doc (doc_purpose_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_doc_type_id ON tmpl_required_doc (doc_type_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_stage_item_template_id ON tmpl_required_doc (stage_item_template_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_tenant_id ON tmpl_required_doc (tenant_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_required_doc_updated_by ON tmpl_required_doc (updated_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_service_contract_type_id ON tmpl_service (contract_type_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_service_created_by ON tmpl_service (created_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_service_tenant_id ON tmpl_service (tenant_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_service_updated_by ON tmpl_service (updated_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_group_created_by ON tmpl_stage_group (created_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_group_service_template_id ON tmpl_stage_group (service_template_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_group_tenant_id ON tmpl_stage_group (tenant_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_group_updated_by ON tmpl_stage_group (updated_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_item_created_by ON tmpl_stage_item (created_by);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_item_specialization_id ON tmpl_stage_item (specialization_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_item_stage_group_template_id ON tmpl_stage_item (stage_group_template_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_item_tenant_id ON tmpl_stage_item (tenant_id);
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_item_updated_by ON tmpl_stage_item (updated_by);

-- ── 3b. Multi-Tenant Hot-Path Indexes ─────────────────────────────────────
-- Most queries filter by tenant_id + is_active or tenant_id + is_deleted

CREATE INDEX IF NOT EXISTS idx_auth_role_tenant_active ON auth_role (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_auth_user_account_tenant_active ON auth_user_account (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cont_ref_act_status_tenant_active ON cont_ref_act_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_status_tenant_active ON cont_ref_contract_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cont_ref_contract_type_tenant_active ON cont_ref_contract_type (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cont_ref_court_tenant_active ON cont_ref_court (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cont_template_tenant_active ON cont_template (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cpty_org_bank_account_tenant_active ON cpty_org_bank_account (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cpty_organization_tenant_active ON cpty_organization (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_cpty_ref_customer_type_tenant_active ON cpty_ref_customer_type (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_exec_ref_authority_tenant_active ON exec_ref_authority (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_purpose_tenant_active ON exec_ref_doc_purpose (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_status_tenant_active ON exec_ref_doc_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_exec_ref_doc_type_tenant_active ON exec_ref_doc_type (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_exec_ref_stage_status_tenant_active ON exec_ref_stage_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fin_ref_amount_mode_tenant_active ON fin_ref_amount_mode (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fin_ref_currency_tenant_active ON fin_ref_currency (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fin_ref_invoice_status_tenant_active ON fin_ref_invoice_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fin_ref_payment_method_tenant_active ON fin_ref_payment_method (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_status_tenant_active ON fin_ref_schedule_item_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fin_ref_schedule_item_type_tenant_active ON fin_ref_schedule_item_type (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_fs_ref_file_category_tenant_active ON fs_ref_file_category (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_ntf_employee_channel_tenant_active ON ntf_employee_channel (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_ntf_ref_channel_tenant_active ON ntf_ref_channel (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_ntf_ref_event_tenant_active ON ntf_ref_event (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_ntf_ref_priority_tenant_active ON ntf_ref_priority (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_ntf_ref_status_tenant_active ON ntf_ref_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_ntf_template_tenant_active ON ntf_template (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_obj_object_tenant_active ON obj_object (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_status_tenant_active ON obj_ref_object_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_obj_ref_object_type_tenant_active ON obj_ref_object_type (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_bank_account_tenant_active ON org_bank_account (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_company_tenant_active ON org_company (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_department_tenant_active ON org_department (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_employee_tenant_active ON org_employee (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_ref_employee_position_tenant_active ON org_ref_employee_position (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_ref_legal_form_tenant_active ON org_ref_legal_form (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_org_ref_specialization_tenant_active ON org_ref_specialization (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_task_ref_meeting_type_tenant_active ON task_ref_meeting_type (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_task_ref_task_priority_tenant_active ON task_ref_task_priority (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_task_ref_task_status_tenant_active ON task_ref_task_status (tenant_id) WHERE is_active = TRUE;
CREATE INDEX IF NOT EXISTS idx_tmpl_service_tenant_active ON tmpl_service (tenant_id) WHERE is_active = TRUE;

CREATE INDEX IF NOT EXISTS idx_cont_acceptance_act_tenant_not_deleted ON cont_acceptance_act (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_cont_amendment_tenant_not_deleted ON cont_amendment (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_cont_contract_tenant_not_deleted ON cont_contract (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_cpty_organization_tenant_not_deleted ON cpty_organization (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_cpty_person_tenant_not_deleted ON cpty_person (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_exec_document_tenant_not_deleted ON exec_document (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_tenant_not_deleted ON exec_stage_group (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_tenant_not_deleted ON exec_stage_item (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_fin_invoice_tenant_not_deleted ON fin_invoice (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_fin_payment_tenant_not_deleted ON fin_payment (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_tenant_not_deleted ON fin_schedule_item (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_obj_object_tenant_not_deleted ON obj_object (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_task_meeting_tenant_not_deleted ON task_meeting (tenant_id) WHERE is_deleted = FALSE;
CREATE INDEX IF NOT EXISTS idx_task_task_tenant_not_deleted ON task_task (tenant_id) WHERE is_deleted = FALSE;

-- ── 3c. Business-Logic Composite Indexes ──────────────────────────────────

CREATE INDEX IF NOT EXISTS idx_cont_contract_tenant_id_status_id ON cont_contract (tenant_id, status_id);  -- Contract list by status
CREATE INDEX IF NOT EXISTS idx_cont_contract_company_id_contract_date ON cont_contract (company_id, contract_date DESC);  -- Contracts by company
CREATE INDEX IF NOT EXISTS idx_cont_contract_object_id ON cont_contract (object_id);  -- Contracts by object
CREATE INDEX IF NOT EXISTS idx_exec_stage_group_contract_id_sort_order ON exec_stage_group (contract_id, sort_order);  -- Stages for contract
CREATE INDEX IF NOT EXISTS idx_exec_stage_item_stage_group_id_sort_order ON exec_stage_item (stage_group_id, sort_order);  -- Items within stage group
CREATE INDEX IF NOT EXISTS idx_exec_document_stage_item_id_sort_order ON exec_document (stage_item_id, sort_order);  -- Documents per stage item
CREATE INDEX IF NOT EXISTS idx_fin_schedule_item_contract_id_sort_order ON fin_schedule_item (contract_id, sort_order);  -- Payment schedule for contract
CREATE INDEX IF NOT EXISTS idx_fin_invoice_contract_id_invoice_date ON fin_invoice (contract_id, invoice_date DESC);  -- Invoices by contract
CREATE INDEX IF NOT EXISTS idx_fin_payment_contract_id_payment_date ON fin_payment (contract_id, payment_date DESC);  -- Payments by contract
CREATE INDEX IF NOT EXISTS idx_task_task_tenant_id_status_id_deadline ON task_task (tenant_id, status_id, deadline);  -- Task board query
CREATE INDEX IF NOT EXISTS idx_task_assignee_employee_id_task_id ON task_assignee (employee_id, task_id);  -- Tasks assigned to employee
CREATE INDEX IF NOT EXISTS idx_task_comment_task_id_created_at ON task_comment (task_id, created_at DESC);  -- Comments timeline
CREATE INDEX IF NOT EXISTS idx_ntf_notification_employee_id_is_read_created_at ON ntf_notification (employee_id, is_read, created_at DESC);  -- Notification feed
CREATE INDEX IF NOT EXISTS idx_ntf_delivery_notification_id_status_id ON ntf_delivery (notification_id, status_id);  -- Delivery status tracking
CREATE INDEX IF NOT EXISTS idx_sys_audit_log_tenant_id_entity_table_entity_id ON sys_audit_log (tenant_id, entity_table, entity_id);  -- Audit lookup
CREATE INDEX IF NOT EXISTS idx_sys_audit_log_tenant_id_created_at ON sys_audit_log (tenant_id, created_at DESC);  -- Audit timeline
CREATE INDEX IF NOT EXISTS idx_obj_object_tenant_id_status_id ON obj_object (tenant_id, status_id);  -- Object list by status
CREATE INDEX IF NOT EXISTS idx_org_employee_company_id_department_id ON org_employee (company_id, department_id) WHERE is_active = TRUE;  -- Org chart
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_file_id ON fs_file_usage (file_id);  -- File references
CREATE INDEX IF NOT EXISTS idx_fs_file_usage_document_version_id ON fs_file_usage (document_version_id) WHERE document_version_id IS NOT NULL;  -- File by doc version
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_group_service_template_id_sort_order ON tmpl_stage_group (service_template_id, sort_order);  -- Template stages
CREATE INDEX IF NOT EXISTS idx_tmpl_stage_item_stage_group_template_id_sort_order ON tmpl_stage_item (stage_group_template_id, sort_order);  -- Template items
CREATE INDEX IF NOT EXISTS idx_tmpl_payment_schedule_service_template_id_sort_order ON tmpl_payment_schedule (service_template_id, sort_order);  -- Payment template items
CREATE INDEX IF NOT EXISTS idx_cont_contract_status_history_contract_id_created_at ON cont_contract_status_history (contract_id, created_at DESC);  -- Contract history
CREATE INDEX IF NOT EXISTS idx_exec_document_status_history_document_id_created_at ON exec_document_status_history (document_id, created_at DESC);  -- Document history
CREATE INDEX IF NOT EXISTS idx_task_status_history_task_id_created_at ON task_status_history (task_id, created_at DESC);  -- Task history

-- ── 3d. GIN Trigram Indexes (text search with ILIKE) ──────────────────────

CREATE INDEX IF NOT EXISTS idx_org_employee_last_name_trgm ON org_employee USING gin (last_name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_org_employee_first_name_trgm ON org_employee USING gin (first_name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_org_company_name_trgm ON org_company USING gin (name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_cpty_organization_name_trgm ON cpty_organization USING gin (name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_cpty_person_last_name_trgm ON cpty_person USING gin (last_name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_cpty_person_first_name_trgm ON cpty_person USING gin (first_name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_obj_object_name_trgm ON obj_object USING gin (name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_obj_object_address_trgm ON obj_object USING gin (address gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_cont_contract_contract_number_trgm ON cont_contract USING gin (contract_number gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_auth_user_account_login_trgm ON auth_user_account USING gin (login gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_task_task_title_trgm ON task_task USING gin (title gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_exec_document_doc_name_trgm ON exec_document USING gin (doc_name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_fs_file_original_name_trgm ON fs_file USING gin (original_name gin_trgm_ops);
CREATE INDEX IF NOT EXISTS idx_task_meeting_title_trgm ON task_meeting USING gin (title gin_trgm_ops);


-- ════════════════════════════════════════════════════════════════════════════
-- 4. AUTO-UPDATE TRIGGER for updated_at
-- ════════════════════════════════════════════════════════════════════════════

CREATE OR REPLACE FUNCTION trg_set_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Apply to all tables that have updated_at column
DO $$
DECLARE
    tbl TEXT;
BEGIN
    FOR tbl IN
        SELECT table_name
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND column_name = 'updated_at'
    LOOP
        EXECUTE format(
            'CREATE TRIGGER trg_%s_updated_at
             BEFORE UPDATE ON %I
             FOR EACH ROW
             EXECUTE FUNCTION trg_set_updated_at()',
            tbl, tbl
        );
    END LOOP;
END;
$$;


-- ════════════════════════════════════════════════════════════════════════════
-- 5. ROW-LEVEL SECURITY (RLS) — Tenant Isolation
-- ════════════════════════════════════════════════════════════════════════════
-- USAGE: SET app.current_tenant_id = '1'; before each session/transaction
-- Uncomment the block below to activate.

/*
DO $$
DECLARE
    tbl TEXT;
BEGIN
    FOR tbl IN
        SELECT table_name
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND column_name = 'tenant_id'
    LOOP
        EXECUTE format('ALTER TABLE %I ENABLE ROW LEVEL SECURITY', tbl);
        EXECUTE format(
            'CREATE POLICY tenant_isolation_%s ON %I
             USING (tenant_id = current_setting(''app.current_tenant_id'')::INTEGER)
             WITH CHECK (tenant_id = current_setting(''app.current_tenant_id'')::INTEGER)',
            tbl, tbl
        );
    END LOOP;
END;
$$;
*/

COMMIT;


-- ============================================================================
-- MIGRATION SUMMARY
-- ============================================================================
-- Tables:            89
-- Foreign keys:      405
-- FK indexes:        ~501 (B-tree + composite + partial + GIN)
-- Triggers:          auto updated_at on all applicable tables
-- RLS:               prepared (commented out)
-- ============================================================================
