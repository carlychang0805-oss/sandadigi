# sys_issuereport_status — 問題狀態

> **版本**: 2.2.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-003 v1.7.0、F-002 v1.4.0

## 資料表說明

問題回報狀態主檔，供前台顯示中文名稱、後台篩選下拉與 Workflow 排序。七態種子見下方；轉換規則見 F-003 FR-002。

> **命名**：舊名 `issue_status` 已廢止。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | 說明 |
|------|------|------|------|------|
| status_code | VARCHAR(20) | N | — | 狀態代碼（PK） |
| status_name | VARCHAR(50) | N | — | 狀態顯示名稱（UNIQUE） |
| created_at | TIMESTAMP | N | `now()` | 建立時間 |
| created_by | UUID | N | — | 建立者 ID |
| updated_at | TIMESTAMP | Y | — | 最後更新時間 |
| updated_by | UUID | Y | — | 最後更新者 ID |
| is_invalid | BOOLEAN | N | `false` | 軟刪除標記 |

### Workflow 順序（清單／下拉排序）

| status_code | status_name | 順序 |
|-------------|-------------|------|
| backlog | 待整理 | 0 |
| pending | 待處理 | 1 |
| in_progress | 處理中 | 2 |
| done | 已完成（待確認） | 3 |
| user_confirmed | 使用者已確認 | 4 |
| confirm_rejected | 確認未通過 | 4 |
| closed | 已結案 | 5 |

> `user_confirmed` 與 `confirm_rejected` 同序（4），為 `done` 的平行出口。

## Create Table SQL

```sql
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

COMMENT ON TABLE sys_issuereport_status IS '問題回報狀態';
COMMENT ON COLUMN sys_issuereport_status.status_code IS '狀態代碼';
COMMENT ON COLUMN sys_issuereport_status.status_name IS '狀態名稱';
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `pk_sys_issuereport_status` | `status_code` | PRIMARY KEY | 主鍵 |
| `uq_sys_issuereport_status_status_name` | `status_name` | UNIQUE | 顯示名唯一 |

```sql
CREATE UNIQUE INDEX IF NOT EXISTS uq_sys_issuereport_status_status_name
    ON sys_issuereport_status (status_name);
```

## Insert / Seed Example

```sql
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
```

## JSON Example (camelCase)

```json
{
  "statusCode": "done",
  "statusName": "已完成（待確認）"
}
```

## Entity 對照

| DB 表 | Entity 屬性 | DbSet | 備註 |
|-------|--------------|-------|------|
| `sys_issuereport_status` | `IssueStatus` | `IssueStatuses` | legacy 表名仍為 `issue_status` |

**legacy**：`IssueReport-Site/40_Development/issue-report-site/IssueReportEntities/Entities/IssueStatus.cs`

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 2.0.0 | Rewrite SSoT；七態種子與 F-003 §1.3 對齊 | — |
| 2026-06-09 | 2.1.0 | 表名 `issue_status` → `sys_issuereport_status` | — |
| 2026-06-09 | 2.2.0 | 補齊標準稽核欄位五欄 | — |
