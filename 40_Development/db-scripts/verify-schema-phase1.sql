-- IssueReport Phase1 Schema 驗證查詢
-- 執行 migrate 後可跑此腳本確認狀態

-- 1. 主檔關鍵欄位是否存在
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'sys_issuereport'
  AND column_name IN (
      'user_confirmation_at', 'report_at',
      'created_by', 'updated_at', 'updated_by', 'is_invalid'
  )
ORDER BY column_name;

-- 2. 七態種子是否齊全
SELECT status_code, status_name
FROM sys_issuereport_status
ORDER BY
    CASE status_code
        WHEN 'backlog' THEN 0
        WHEN 'pending' THEN 1
        WHEN 'in_progress' THEN 2
        WHEN 'done' THEN 3
        WHEN 'user_confirmed' THEN 4
        WHEN 'confirm_rejected' THEN 4
        WHEN 'closed' THEN 5
        ELSE 99
    END,
    status_code;

-- 3. 預期七筆
SELECT COUNT(*) AS status_count
FROM sys_issuereport_status
WHERE status_code IN (
    'backlog', 'pending', 'in_progress', 'done',
    'user_confirmed', 'confirm_rejected', 'closed'
);

-- 4. 每日序號表是否存在
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name = 'sys_issuereport_dailyseq';

-- 5. 回覆歷程表是否存在
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name = 'sys_issuereport_feedback';

-- 5. 回覆歷程表是否存在
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name = 'sys_issuereport_feedback';

-- 6. 五表標準稽核欄位是否齊全
SELECT
    t.table_name,
    COUNT(*) FILTER (WHERE c.column_name = 'created_at')   AS has_created_at,
    COUNT(*) FILTER (WHERE c.column_name = 'created_by')   AS has_created_by,
    COUNT(*) FILTER (WHERE c.column_name = 'updated_at')   AS has_updated_at,
    COUNT(*) FILTER (WHERE c.column_name = 'updated_by')   AS has_updated_by,
    COUNT(*) FILTER (WHERE c.column_name = 'is_invalid')   AS has_is_invalid
FROM information_schema.tables AS t
LEFT JOIN information_schema.columns AS c
    ON c.table_schema = t.table_schema
   AND c.table_name = t.table_name
   AND c.column_name IN (
       'created_at', 'created_by', 'updated_at', 'updated_by', 'is_invalid'
   )
WHERE t.table_schema = 'public'
  AND t.table_name IN (
      'sys_issuereport',
      'sys_issuereport_feedback',
      'sys_issuereport_status',
      'sys_issuereport_dailyseq',
      'system_module'
  )
GROUP BY t.table_name
ORDER BY t.table_name;

-- 7. 回覆歷程 feedback_by 欄位
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'sys_issuereport_feedback'
  AND column_name = 'feedback_by';
