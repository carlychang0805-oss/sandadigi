-- IssueReport Phase1 重構遷移
-- SSoT: IssueReport-Rewrite/30_SystemDesign/Tables/問題回報/
-- 對齊: F-001 v1.2.0、F-003 v1.5.0
-- Idempotent: 可重複執行

-- 0a. 表名遷移（legacy issue_reports → sys_issuereport）
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'issue_reports'
    ) AND NOT EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'sys_issuereport'
    ) THEN
        ALTER TABLE issue_reports RENAME TO sys_issuereport;
    END IF;
END $$;

-- 0b. 表名遷移（legacy issue_status → sys_issuereport_status）
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'issue_status'
    ) AND NOT EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'sys_issuereport_status'
    ) THEN
        ALTER TABLE issue_status RENAME TO sys_issuereport_status;
    END IF;
END $$;

-- 0c. 表名遷移（legacy issue_report_daily_seq → sys_issuereport_dailyseq）
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'issue_report_daily_seq'
    ) AND NOT EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'sys_issuereport_dailyseq'
    ) THEN
        ALTER TABLE issue_report_daily_seq RENAME TO sys_issuereport_dailyseq;
    END IF;
END $$;

-- 1. 新增欄位
ALTER TABLE sys_issuereport
    ADD COLUMN IF NOT EXISTS user_confirmation_at TIMESTAMP NULL;

ALTER TABLE sys_issuereport
    ADD COLUMN IF NOT EXISTS report_at TIMESTAMP NULL;

-- 舊資料回填：report_at 預設等同 created_at
UPDATE sys_issuereport
SET report_at = created_at
WHERE report_at IS NULL AND created_at IS NOT NULL;

ALTER TABLE sys_issuereport
    ALTER COLUMN report_at SET DEFAULT now();

UPDATE sys_issuereport
SET report_at = now()
WHERE report_at IS NULL;

ALTER TABLE sys_issuereport
    ALTER COLUMN report_at SET NOT NULL;

-- 2. 更新 done 顯示名稱
UPDATE sys_issuereport_status
SET status_name = '已完成（待確認）'
WHERE status_code = 'done'
  AND status_name <> '已完成（待確認）';

-- 4. 處理回覆歷程表
CREATE TABLE IF NOT EXISTS sys_issuereport_feedback (
    id                  UUID            NOT NULL DEFAULT gen_random_uuid(),
    issuereport_id      UUID            NOT NULL,
    seq                 INT             NOT NULL,
    from_status_code    VARCHAR(20)     NULL,
    to_status_code      VARCHAR(20)     NOT NULL,
    feedback_text       TEXT            NULL,
    feedback_at         TIMESTAMP       NOT NULL DEFAULT now(),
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

-- 4b. seq 依 issuereport_id 自動遞增（INSERT 可不傳 seq）
CREATE OR REPLACE FUNCTION trg_sys_issuereport_feedback_set_seq()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.seq IS NULL OR NEW.seq <= 0 THEN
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
