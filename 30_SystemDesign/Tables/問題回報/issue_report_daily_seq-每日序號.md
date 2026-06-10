# issue_report_daily_seq — 每日案號序號

> **版本**: 2.0.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-001 v1.2.0

## 資料表說明

維護每日案號序號，供 F-001 建立回報時產生 `IR-YYYYMMDD-NNN` 格式案號。與 `sys_issuereport` 為邏輯關聯（非 FK）。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | 說明 |
|------|------|------|------|------|
| report_date | DATE | N | — | 回報日期（PK） |
| last_number | INT | N | — | 當日最後序號 |

案號格式：`IR-{report_date:yyyyMMdd}-{last_number:D3}`

## Create Table SQL

```sql
CREATE TABLE IF NOT EXISTS issue_report_daily_seq (
    report_date   DATE  NOT NULL,
    last_number   INT   NOT NULL,
    CONSTRAINT issue_report_daily_seq_pkey PRIMARY KEY (report_date)
);
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `issue_report_daily_seq_pkey` | `report_date` | PRIMARY KEY | 主鍵 |

## Insert Example

```sql
INSERT INTO issue_report_daily_seq (report_date, last_number)
VALUES (CURRENT_DATE, 0)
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

| DB 欄位 | Entity 屬性 | DbSet |
|---------|--------------|-------|
| `issue_report_daily_seq` | `IssueReportDailySeq` | `IssueReportDailySeqs` |

**legacy**：`IssueReport-Site/40_Development/issue-report-site/IssueReportEntities/Entities/IssueReportDailySeq.cs`

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 2.0.0 | Rewrite SSoT 完整 Schema | — |
