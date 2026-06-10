-- IssueReport Phase2：回覆歷程新增 feedback_by（回覆／處理人員 ID，OAuth 後解析顯示名）
-- 負責人：IssueReport-Rewrite
-- 影響：sys_issuereport_feedback
-- 回滾：ALTER TABLE sys_issuereport_feedback DROP COLUMN IF EXISTS feedback_by;

ALTER TABLE sys_issuereport_feedback
    ADD COLUMN IF NOT EXISTS feedback_by UUID NULL;

UPDATE sys_issuereport_feedback
SET feedback_by = created_by
WHERE feedback_by IS NULL;

ALTER TABLE sys_issuereport_feedback
    ALTER COLUMN feedback_by SET NOT NULL;
