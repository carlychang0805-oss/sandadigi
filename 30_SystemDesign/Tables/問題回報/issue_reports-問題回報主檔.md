# issue_reports — 問題回報主檔

> **版本**: 2.0.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-001 v1.2.0、F-002 v1.3.0、F-003 v1.5.0

## 資料表說明

儲存使用者提交之問題回報、維運處理回覆與使用者確認結果。關聯表：`issue_status`（狀態）、`system_module`（受影響系統）、`issue_report_daily_seq`（案號序號，邏輯關聯）。

**Phase 5 前**：維持 `public` schema，不遷移 `sanjeou`、不補 `created_by`／`updated_by`／`is_invalid`。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | FK | 應用層上限 | 說明 |
|------|------|------|------|-----|-----------|------|
| id | UUID | N | `gen_random_uuid()` | — | — | 主鍵 |
| report_number | VARCHAR(32) | Y | — | — | — | 案號 `IR-YYYYMMDD-NNN`，UNIQUE |
| system_module_code | VARCHAR(50) | N | — | `system_module.system_module_code` | — | 受影響系統代碼 |
| reporter_name | VARCHAR(100) | N | — | — | 100 字 | 回報人姓名（F-001） |
| issue_description | TEXT | N | — | — | 4000 字 | 問題描述（F-001） |
| status_code | VARCHAR(20) | N | — | `issue_status.status_code` | — | 狀態代碼（七態） |
| created_at | TIMESTAMP | N | `now()` | — | — | 建立時間 |
| issue_feedback | TEXT | Y | — | — | 2000 字 | 處理回覆（F-003 維運） |
| feedback_at | TIMESTAMP | Y | — | — | — | 維運提交回覆時間（F-003） |
| user_confirmation_at | TIMESTAMP | Y | — | — | — | 使用者確認時間（F-001 FR-004） |

### FR 讀寫矩陣

| 欄位 | F-001 | F-002 | F-003 |
|------|-------|-------|-------|
| 新建（姓名、系統、描述、狀態） | 寫 | 讀 | 讀 |
| status_code（使用者確認） | 寫 | 讀 | — |
| issue_feedback、feedback_at | 讀 | 讀 | 寫 |
| user_confirmation_at | 寫 | 讀 | 讀 |

## Event Time（§4.7 對照）

| 語意 | 欄位 | 寫入者 |
|------|------|--------|
| 建立 | `created_at` | F-001 |
| 維運回覆 | `feedback_at` | F-003 |
| 使用者確認 | `user_confirmation_at` | F-001 |

## Create Table SQL

```sql
CREATE TABLE IF NOT EXISTS issue_reports (
    id                  UUID            NOT NULL DEFAULT gen_random_uuid(),
    report_number       VARCHAR(32)     NULL,
    system_module_code  VARCHAR(50)     NOT NULL,
    reporter_name       VARCHAR(100)    NOT NULL,
    issue_description   TEXT            NOT NULL,
    status_code         VARCHAR(20)     NOT NULL,
    created_at          TIMESTAMP       NOT NULL DEFAULT now(),
    issue_feedback      TEXT            NULL,
    feedback_at         TIMESTAMP       NULL,
    user_confirmation_at TIMESTAMP      NULL,
    CONSTRAINT pk_issue_reports PRIMARY KEY (id),
    CONSTRAINT fk_issue_reports_status
        FOREIGN KEY (status_code) REFERENCES issue_status (status_code),
    CONSTRAINT fk_issue_reports_system_module
        FOREIGN KEY (system_module_code) REFERENCES system_module (system_module_code)
);
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `pk_issue_reports` | `id` | PRIMARY KEY | 主鍵 |
| `uq_issue_reports_report_number` | `report_number` | UNIQUE | 案號唯一 |
| `idx_issue_reports_created_at` | `created_at` DESC | INDEX | 清單排序（F-001、F-002） |

```sql
CREATE UNIQUE INDEX IF NOT EXISTS uq_issue_reports_report_number
    ON issue_reports (report_number);

CREATE INDEX IF NOT EXISTS idx_issue_reports_created_at
    ON issue_reports (created_at DESC);
```

## Insert Example

```sql
INSERT INTO issue_reports (
    report_number, system_module_code, reporter_name,
    issue_description, status_code
) VALUES (
    'IR-20260609-001',
    'EIP',
    '王小明',
    '登入後選單無法載入',
    'backlog'
);
```

## JSON Example (camelCase)

```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "reportNumber": "IR-20260609-001",
  "systemModuleCode": "EIP",
  "reporterName": "王小明",
  "issueDescription": "登入後選單無法載入",
  "statusCode": "backlog",
  "createdAt": "2026-06-09T10:30:00",
  "issueFeedback": null,
  "feedbackAt": null,
  "userConfirmationAt": null
}
```

## Entity 對照

| DB 欄位 | Entity 屬性 | DbSet |
|---------|--------------|-------|
| `issue_reports` | `IssueReportRecord` | `IssueReports` |

**legacy 實作路徑**（待遷移對齊 `user_confirmation_at`）：

`IssueReport-Site/40_Development/issue-report-site/IssueReportEntities/Entities/IssueReportRecord.cs`

## Phase 5 升級預留

未來可新增：`created_by`、`updated_at`、`updated_by`、`is_invalid`；遷移至 `sanjeou` schema。本階段不實作。

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 2.0.0 | Rewrite SSoT 完整 Schema；對齊 F-001 v1.2 / F-003 v1.5 | — |
