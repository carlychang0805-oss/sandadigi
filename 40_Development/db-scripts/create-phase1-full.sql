-- IssueReport Phase1 全新建庫（Greenfield）
-- SSoT: IssueReport-Rewrite/30_SystemDesign/Tables/問題回報/
-- 對齊: F-001 v1.3.0、F-002 v1.4.0、F-003 v1.7.0
-- Schema: public（Phase 1）
-- 前置: PostgreSQL 13+；資料庫已建立；執行角色具 CREATE 權限
-- 執行後請接著: seed-phase1.sql → verify-schema-phase1.sql

-- ---------------------------------------------------------------------------
-- 1. system_module（受影響系統下拉）
-- ---------------------------------------------------------------------------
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

COMMENT ON TABLE system_module IS '系統模組主檔';
COMMENT ON COLUMN system_module.module_id IS '模組唯一識別 (UUID，自動產生)';
COMMENT ON COLUMN system_module.module_name IS '模組名稱';
COMMENT ON COLUMN system_module.system_module_code IS '模組代碼';

-- ---------------------------------------------------------------------------
-- 2. sys_issuereport_status（七態）
-- ---------------------------------------------------------------------------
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

COMMENT ON TABLE sys_issuereport_status IS '問題回報狀態';
COMMENT ON COLUMN sys_issuereport_status.status_code IS '狀態代碼';
COMMENT ON COLUMN sys_issuereport_status.status_name IS '狀態名稱';

-- ---------------------------------------------------------------------------
-- 3. sys_issuereport_dailyseq（案號序號）
-- ---------------------------------------------------------------------------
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

-- ---------------------------------------------------------------------------
-- 4. sys_issuereport（主檔）
-- ---------------------------------------------------------------------------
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

-- ---------------------------------------------------------------------------
-- 5. sys_issuereport_feedback（處理回覆歷程）
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS sys_issuereport_feedback (
    id                  UUID            NOT NULL DEFAULT gen_random_uuid(),
    issuereport_id      UUID            NOT NULL,
    seq                 INT             NOT NULL,
    from_status_code    VARCHAR(20)     NULL,
    to_status_code      VARCHAR(20)     NOT NULL,
    feedback_text       TEXT            NULL,
    feedback_at         TIMESTAMP       NOT NULL DEFAULT now(),
    created_at          TIMESTAMP       NOT NULL DEFAULT now(),
    created_by          UUID            NOT NULL,
    updated_at          TIMESTAMP       NULL,
    updated_by          UUID            NULL,
    is_invalid          BOOLEAN         NOT NULL DEFAULT false,
    CONSTRAINT pk_sys_issuereport_feedback PRIMARY KEY (id),
    CONSTRAINT fk_sys_issuereport_feedback_report
        FOREIGN KEY (issuereport_id) REFERENCES sys_issuereport (id),
    CONSTRAINT fk_sys_issuereport_feedback_from_status
        FOREIGN KEY (from_status_code) REFERENCES sys_issuereport_status (status_code),
    CONSTRAINT fk_sys_issuereport_feedback_to_status
        FOREIGN KEY (to_status_code) REFERENCES sys_issuereport_status (status_code),
    CONSTRAINT uq_sys_issuereport_feedback_report_seq
        UNIQUE (issuereport_id, seq)
);

CREATE INDEX IF NOT EXISTS idx_sys_issuereport_feedback_report_at
    ON sys_issuereport_feedback (issuereport_id, feedback_at DESC);

-- seq 依 issuereport_id 自動遞增
CREATE OR REPLACE FUNCTION trg_sys_issuereport_feedback_set_seq()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.seq IS NULL THEN
        SELECT COALESCE(MAX(f.seq), 0) + 1
        INTO NEW.seq
        FROM sys_issuereport_feedback AS f
        WHERE f.issuereport_id = NEW.issuereport_id;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS sys_issuereport_feedback_set_seq
    ON sys_issuereport_feedback;

CREATE TRIGGER sys_issuereport_feedback_set_seq
    BEFORE INSERT ON sys_issuereport_feedback
    FOR EACH ROW
    EXECUTE FUNCTION trg_sys_issuereport_feedback_set_seq();
