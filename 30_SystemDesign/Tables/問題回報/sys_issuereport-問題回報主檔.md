# sys_issuereport — 問題回報主檔

> **版本**: 2.5.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-001 v1.3.0、F-002 v1.4.0、F-003 v1.7.0

## 資料表說明

儲存使用者提交之問題回報、維運處理回覆與使用者確認結果。關聯表：`sys_issuereport_status`（狀態）、`system_module`（受影響系統）、`sys_issuereport_dailyseq`（案號序號，邏輯關聯）。

> **命名**：主檔表名 `sys_issuereport`（對齊 EIP `sys_*` 慣例）。舊名 `issue_reports` 已廢止。

**與 `sanjeou.sys_module` 區隔**：`system_module_code` FK 指向本機 `system_module.system_module_code`（受影響系統下拉），**非** EIP 模組註冊表 `sys_module.module_code`。

**Schema**：Phase 1 維持 `public`；稽核欄位已對齊 `database-coding-standards` §2.1。`sanjeou` schema 遷移另案（Phase 5）。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | FK | 應用層上限 | 說明 |
|------|------|------|------|-----|-----------|------|
| id | UUID | N | `gen_random_uuid()` | — | — | 主鍵 |
| report_number | VARCHAR(32) | Y | — | — | — | 案號 `IR-YYYYMMDD-NNN`，UNIQUE |
| system_module_code | VARCHAR(50) | N | — | `system_module.system_module_code` | — | 受影響系統代碼 |
| reporter_name | VARCHAR(100) | N | — | — | 100 字 | 回報人姓名（F-001） |
| issue_description | TEXT | N | — | — | 4000 字 | 問題描述（F-001） |
| status_code | VARCHAR(20) | N | — | `sys_issuereport_status.status_code` | — | 狀態代碼（七態） |
| report_at | TIMESTAMP | N | `now()` | — | — | 回報提交時間（業務事件；F-001 FR-001） |
| created_at | TIMESTAMP | N | `now()` | — | — | 資料列建立時間 |
| issue_feedback | TEXT | Y | — | — | 2000 字 | **最新一筆**處理回覆投影（詳見 `sys_issuereport_feedback`） |
| feedback_at | TIMESTAMP | Y | — | — | — | 維運提交回覆時間（F-003） |
| user_confirmation_at | TIMESTAMP | Y | — | — | — | 使用者確認時間（F-001 FR-004） |
| created_by | UUID | N | — | — | — | 建立者 ID |
| updated_at | TIMESTAMP | Y | — | — | — | 最後更新時間 |
| updated_by | UUID | Y | — | — | — | 最後更新者 ID |
| is_invalid | BOOLEAN | N | `false` | — | — | 軟刪除標記；查詢須 `WHERE is_invalid = false` |

### FR 讀寫矩陣

| 欄位 | F-001 | F-002 | F-003 |
|------|-------|-------|-------|
| 新建（姓名、系統、描述、狀態、`report_at`） | 寫 | 讀 | 讀 |
| status_code（使用者確認） | 寫 | 讀 | — |
| issue_feedback、feedback_at（最新投影） | 讀 | 讀 | 寫 |
| `sys_issuereport_feedback` | — | — | 寫（F-003 每次提交 append） |
| user_confirmation_at | 寫 | 讀 | 讀 |

## Event Time（§4.7 對照）

| 語意 | 欄位 | 寫入者 |
|------|------|--------|
| 回報提交 | `report_at` | F-001（與 `created_at` 通常同值；語意分離） |
| 資料列建立 | `created_at` | F-001 |
| 維運回覆（最新） | `feedback_at` | F-003 |
| 使用者確認 | `user_confirmation_at` | F-001 |

> 清單「回報時間」建議顯示 `report_at`；若未遷移舊資料可 fallback `created_at`。

## Create Table SQL

```sql
CREATE TABLE IF NOT EXISTS sys_issuereport (
    id                  UUID            NOT NULL DEFAULT gen_random_uuid(),
    report_number       VARCHAR(32)     NULL,
    system_module_code  VARCHAR(50)     NOT NULL,
    reporter_name       VARCHAR(100)    NOT NULL,
    issue_description   TEXT            NOT NULL,
    status_code         VARCHAR(20)     NOT NULL,
    report_at           TIMESTAMP       NOT NULL DEFAULT now(),
    created_at          TIMESTAMP       NOT NULL DEFAULT now(),
    issue_feedback      TEXT            NULL,
    feedback_at         TIMESTAMP       NULL,
    user_confirmation_at TIMESTAMP      NULL,
    created_by          UUID            NOT NULL,
    updated_at          TIMESTAMP       NULL,
    updated_by          UUID            NULL,
    is_invalid          BOOLEAN         NOT NULL DEFAULT false,
    CONSTRAINT pk_sys_issuereport PRIMARY KEY (id),
    CONSTRAINT fk_sys_issuereport_status
        FOREIGN KEY (status_code) REFERENCES sys_issuereport_status (status_code),
    CONSTRAINT fk_sys_issuereport_system_module
        FOREIGN KEY (system_module_code) REFERENCES system_module (system_module_code)
);
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `pk_sys_issuereport` | `id` | PRIMARY KEY | 主鍵 |
| `uq_sys_issuereport_report_number` | `report_number` | UNIQUE | 案號唯一 |
| `idx_sys_issuereport_report_at` | `report_at` DESC | INDEX | 清單排序（F-001、F-002；建議） |
| `idx_sys_issuereport_created_at` | `created_at` DESC | INDEX | 資料列建立時間 |

```sql
CREATE UNIQUE INDEX IF NOT EXISTS uq_sys_issuereport_report_number
    ON sys_issuereport (report_number);

CREATE INDEX IF NOT EXISTS idx_sys_issuereport_report_at
    ON sys_issuereport (report_at DESC);

CREATE INDEX IF NOT EXISTS idx_sys_issuereport_created_at
    ON sys_issuereport (created_at DESC);
```

## Insert Example

```sql
INSERT INTO sys_issuereport (
    report_number, system_module_code, reporter_name,
    issue_description, status_code, created_by
) VALUES (
    'IR-20260609-001',
    'EIP',
    '王小明',
    '登入後選單無法載入',
    'backlog',
    'a1b2c3d4-e5f6-7890-abcd-ef1234567890'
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
  "reportAt": "2026-06-09T10:30:00",
  "createdAt": "2026-06-09T10:30:00",
  "issueFeedback": null,
  "feedbackAt": null,
  "userConfirmationAt": null,
  "createdBy": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "updatedAt": null,
  "updatedBy": null,
  "isInvalid": false
}
```

## Entity 對照

| DB 表 | Entity 屬性 | DbSet | 備註 |
|-------|--------------|-------|------|
| `sys_issuereport` | `IssueReportRecord` | `IssueReports` | legacy Entity 名稱待遷移 |

**legacy 實作路徑**（表名仍為 `issue_reports`，待遷移）：

`IssueReport-Site/40_Development/issue-report-site/IssueReportEntities/Entities/IssueReportRecord.cs`

## 處理回覆歷程（設計決策）

| 儲存 | 用途 |
|------|------|
| [`sys_issuereport_feedback`](sys_issuereport_feedback-處理回覆歷程.md) | **SSoT** — 每次維運提交成功之狀態與回覆 |
| 主檔 `issue_feedback`、`feedback_at` | **投影** — 最新一筆，供 F-001 單欄顯示 |

F-003 Admin/Edit 上區顯示歷程列表（依 `seq` 或 `feedback_at` 排序）；下區 `textarea_issue_feedback` 為**新一筆**輸入，提交後 append 歷程。

## Phase 5 升級預留

遷移至 `sanjeou` schema；EF Core `HasDefaultSchema("sanjeou")` 與全域軟刪除 QueryFilter。

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 2.0.0 | Rewrite SSoT 完整 Schema；對齊 F-001 v1.2 / F-003 v1.5 | — |
| 2026-06-09 | 2.1.0 | 表名 `issue_reports` → `sys_issuereport`；補 `sys_module` 區隔說明 | — |
| 2026-06-09 | 2.2.0 | FK 改指向 `sys_issuereport_status`、`sys_issuereport_dailyseq` | — |
| 2026-06-09 | 2.3.0 | 新增 `report_at`；釐清回覆覆寫 vs 歷程表明細 | — |
| 2026-06-09 | 2.4.0 | 採用 `sys_issuereport_feedback` 歷程表；主檔回覆改為最新投影 | — |
| 2026-06-09 | 2.5.0 | 補齊 `created_by`、`updated_at`、`updated_by`、`is_invalid` | — |
