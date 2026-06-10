-- IssueReport Phase1 種子資料
-- 前置: create-phase1-full.sql 或 migrate-phase1-rewrite-status-and-confirmation.sql 已執行
-- Idempotent: 可重複執行

-- 系統 UUID（種子／無登入脈絡）
-- 00000000-0000-0000-0000-000000000000

-- 1. 七態狀態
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

-- 2. 受影響系統下拉（依實際環境增刪）
INSERT INTO system_module (module_name, system_module_code, created_by) VALUES
    ('企業入口網站', 'EIP', '00000000-0000-0000-0000-000000000000')
ON CONFLICT DO NOTHING;

-- 若需明確以 code 衝突處理，可先確保 uq_system_module_system_module_code 存在後改用：
-- INSERT ... ON CONFLICT (system_module_code) DO NOTHING;
-- （PostgreSQL 需對應 UNIQUE constraint；本專案以 system_module_code 為 UNIQUE index）
