# sys_issuereport_dailyseq — 每日案號序號

> **版本**: 2.2.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-001 v1.3.0

## 資料表說明

維護每日案號序號，供 F-001 建立回報時產生 `IR-YYYYMMDD-NNN` 格式案號。與 `sys_issuereport` 為邏輯關聯（非 FK）。

> **命名**：舊名 `issue_report_daily_seq` 已廢止。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | 說明 |
|------|------|------|------|------|
| report_date | DATE | N | — | 回報日期（PK） |
| last_number | INT | N | — | 當日最後序號 |
| created_at | TIMESTAMP | N | `now()` | 建立時間 |
| created_by | UUID | N | — | 建立者 ID |
| updated_at | TIMESTAMP | Y | — | 最後更新時間 |
| updated_by | UUID | Y | — | 最後更新者 ID |
| is_invalid | BOOLEAN | N | `false` | 軟刪除標記 |

案號格式：`IR-{report_date:yyyyMMdd}-{last_number:D3}`

## Create Table SQL

```sql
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
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `pk_sys_issuereport_dailyseq` | `report_date` | PRIMARY KEY | 主鍵 |

## Insert Example

```sql
INSERT INTO sys_issuereport_dailyseq (report_date, last_number, created_by)
VALUES (CURRENT_DATE, 0, '00000000-0000-0000-0000-000000000000')
ON CONFLICT (report_date) DO NOTHING;
```

## JSON Example (camelCase)

```json
{
  "reportDate": "2026-06-09",
  "lastNumber": 3
}
```

## Entity 對照

| DB 表 | Entity 屬性 | DbSet | 備註 |
|-------|--------------|-------|------|
| `sys_issuereport_dailyseq` | `IssueReportDailySeq` | `IssueReportDailySeqs` | legacy 表名仍為 `issue_report_daily_seq` |

**legacy**：`IssueReport-Site/40_Development/issue-report-site/IssueReportEntities/Entities/IssueReportDailySeq.cs`

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 2.0.0 | Rewrite SSoT 完整 Schema | — |
| 2026-06-09 | 2.1.0 | 表名 `issue_report_daily_seq` → `sys_issuereport_dailyseq` | — |
| 2026-06-09 | 2.2.0 | 補齊標準稽核欄位五欄 | — |
