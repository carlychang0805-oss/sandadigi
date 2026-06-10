-- IssueReport Phase1 空資料庫 Bootstrap
-- SSoT: IssueReport-Rewrite/30_SystemDesign/Tables/問題回報/
-- 用途: feature 等空 DB 首次建置五表與最小種子
-- Idempotent: CREATE IF NOT EXISTS / INSERT ON CONFLICT

-- 系統 UUID（Phase 4 前無操作者脈絡）
-- 00000000-0000-0000-0000-000000000000

CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- 1. 狀態主檔
CREATE TABLE IF NOT EXISTS sys_issuereport_status (
    status_code  VARCHAR(20)  NOT NULL,
    status_name  VARCHAR(50)  NOT NULL,
    created_at   TIMESTAMP    NOT NULL DEFAULT now(),
    created_by   UUID         NOT NULL,
    updated_at   TIMESTAMP    NULL,
    updated_by   UUID         NULL,
    is_invalid   BOOLEAN      NOT NULL DEFAULT false,
    CONSTRAINT pk_sys_issuereport_status PRIMARY KEY (status_code)
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_sys_issuereport_status_status_name
    ON sys_issuereport_status (status_name);

-- 2. 系統模組主檔
CREATE TABLE IF NOT EXISTS system_module (
    module_id           UUID          NOT NULL DEFAULT gen_random_uuid(),
    module_name         VARCHAR(100)  NOT NULL,
    system_module_code  VARCHAR(50)   NOT NULL,
    created_at          TIMESTAMP     NOT NULL DEFAULT now(),
    created_by          UUID          NOT NULL,
    updated_at          TIMESTAMP     NULL,
    updated_by          UUID          NULL,
    is_invalid          BOOLEAN       NOT NULL DEFAULT false,
    CONSTRAINT pk_system_module PRIMARY KEY (module_id)
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_system_module_module_name
    ON system_module (module_name);

CREATE UNIQUE INDEX IF NOT EXISTS uq_system_module_system_module_code
    ON system_module (system_module_code);

-- 3. 每日案號序號
CREATE TABLE IF NOT EXISTS sys_issuereport_dailyseq (
    report_date   DATE       NOT NULL,
    last_number   INT        NOT NULL,
    created_at    TIMESTAMP  NOT NULL DEFAULT now(),
    created_by    UUID       NOT NULL,
    updated_at    TIMESTAMP  NULL,
    updated_by    UUID       NULL,
    is_invalid    BOOLEAN    NOT NULL DEFAULT false,
    CONSTRAINT pk_sys_issuereport_dailyseq PRIMARY KEY (report_date)
);

-- 4. 問題回報主檔
CREATE TABLE IF NOT EXISTS sys_issuereport (
    id                   UUID            NOT NULL DEFAULT gen_random_uuid(),
    report_number        VARCHAR(32)     NULL,
    system_module_code   VARCHAR(50)     NOT NULL,
    reporter_name        VARCHAR(100)    NOT NULL,
    issue_description    TEXT            NOT NULL,
    status_code          VARCHAR(20)     NOT NULL,
    report_at            TIMESTAMP       NOT NULL DEFAULT now(),
    created_at           TIMESTAMP       NOT NULL DEFAULT now(),
    issue_feedback       TEXT            NULL,
    feedback_at          TIMESTAMP       NULL,
    user_confirmation_at TIMESTAMP       NULL,
    created_by           UUID            NOT NULL,
    updated_at           TIMESTAMP       NULL,
    updated_by           UUID            NULL,
    is_invalid           BOOLEAN         NOT NULL DEFAULT false,
    CONSTRAINT pk_sys_issuereport PRIMARY KEY (id),
    CONSTRAINT fk_sys_issuereport_status
        FOREIGN KEY (status_code) REFERENCES sys_issuereport_status (status_code),
    CONSTRAINT fk_sys_issuereport_system_module
        FOREIGN KEY (system_module_code) REFERENCES system_module (system_module_code)
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_sys_issuereport_report_number
    ON sys_issuereport (report_number);

CREATE INDEX IF NOT EXISTS idx_sys_issuereport_report_at
    ON sys_issuereport (report_at DESC);

CREATE INDEX IF NOT EXISTS idx_sys_issuereport_created_at
    ON sys_issuereport (created_at DESC);

-- 5. 七態種子
INSERT INTO sys_issuereport_status (status_code, status_name, created_by) VALUES
    ('backlog',          '待整理',          '00000000-0000-0000-0000-000000000000'),
    ('pending',          '待處理',          '00000000-0000-0000-0000-000000000000'),
    ('in_progress',      '處理中',          '00000000-0000-0000-0000-000000000000'),
    ('done',             '已完成（待確認）', '00000000-0000-0000-0000-000000000000'),
    ('user_confirmed',   '使用者已確認',    '00000000-0000-0000-0000-000000000000'),
    ('confirm_rejected', '確認未通過',      '00000000-0000-0000-0000-000000000000'),
    ('closed',           '已結案',          '00000000-0000-0000-0000-000000000000')
ON CONFLICT (status_code) DO UPDATE
    SET status_name = EXCLUDED.status_name;

-- 6. 系統模組種子（F-001 提交頁下拉）
INSERT INTO system_module (module_name, system_module_code, created_by)
SELECT '企業入口網站', 'EIP', '00000000-0000-0000-0000-000000000000'
WHERE NOT EXISTS (
    SELECT 1 FROM system_module WHERE system_module_code = 'EIP' AND is_invalid = false
);

INSERT INTO system_module (module_name, system_module_code, created_by)
SELECT '庫存管理', 'INV', '00000000-0000-0000-0000-000000000000'
WHERE NOT EXISTS (
    SELECT 1 FROM system_module WHERE system_module_code = 'INV' AND is_invalid = false
);
