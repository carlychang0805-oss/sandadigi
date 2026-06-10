# IssueReport — Entity 與 DbContext 設計

> **SSoT 表結構**：`../../30_SystemDesign/Tables/問題回報/`  
> **Phase 1**：`public` schema；不使用 EF Migrations（DDL 由 db-scripts）

## DbContext 概要

```csharp
// IssueReportEntities/IssueReportDbContext.cs
public class IssueReportDbContext : DbContext
{
    public DbSet<SysIssuereport> SysIssuereports { get; set; }
    public DbSet<SysIssuereportFeedback> SysIssuereportFeedbacks { get; set; }
    public DbSet<SysIssuereportStatus> SysIssuereportStatuses { get; set; }
    public DbSet<SysIssuereportDailyseq> SysIssuereportDailyseqs { get; set; }
    public DbSet<SystemModule> SystemModules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Phase 1：不設 HasDefaultSchema（public）
        // Phase 5：HasDefaultSchema("sanjeou") + 全域軟刪除 QueryFilter
    }
}
```

連線字串：環境變數（如 `ISSUEREPORT_CONNECTION_STRING`），支援 AES 解密（與 EIP 慣例對齊）。

## Entity 對照表

### SysIssuereport（`sys_issuereport`）

| C# 屬性 | DB 欄位 | 型別 | 備註 |
|---------|---------|------|------|
| `Id` | `id` | `Guid` | PK |
| `ReportNumber` | `report_number` | `string?` | 案號，UNIQUE |
| `SystemModuleCode` | `system_module_code` | `string` | FK → system_module |
| `ReporterName` | `reporter_name` | `string` | ≤100 |
| `IssueDescription` | `issue_description` | `string` | ≤4000 驗證於 Service |
| `StatusCode` | `status_code` | `string` | FK → sys_issuereport_status |
| `ReportAt` | `report_at` | `DateTime` | 業務回報時間 |
| `CreatedAt` | `created_at` | `DateTime` | |
| `IssueFeedback` | `issue_feedback` | `string?` | 最新回覆投影 |
| `FeedbackAt` | `feedback_at` | `DateTime?` | |
| `UserConfirmationAt` | `user_confirmation_at` | `DateTime?` | F-001 確認 |
| `CreatedBy` | `created_by` | `Guid` | |
| `UpdatedAt` | `updated_at` | `DateTime?` | |
| `UpdatedBy` | `updated_by` | `Guid?` | |
| `IsInvalid` | `is_invalid` | `bool` | 軟刪除 |

導覽屬性（建議）：

- `Status` → `SysIssuereportStatus`
- `SystemModule` → `SystemModule`
- `Feedbacks` → `ICollection<SysIssuereportFeedback>`

### SysIssuereportFeedback（`sys_issuereport_feedback`）

| C# 屬性 | DB 欄位 | 型別 | 備註 |
|---------|---------|------|------|
| `Id` | `id` | `Guid` | PK |
| `IssuereportId` | `issuereport_id` | `Guid` | FK |
| `Seq` | `seq` | `int` | **INSERT 不傳**；DB trigger 指派 |
| `FromStatusCode` | `from_status_code` | `string?` | FK |
| `ToStatusCode` | `to_status_code` | `string` | FK |
| `FeedbackText` | `feedback_text` | `string?` | ≤2000 |
| `FeedbackAt` | `feedback_at` | `DateTime` | |
| `CreatedAt` | `created_at` | `DateTime` | |
| `CreatedBy` | `created_by` | `Guid` | |
| `UpdatedAt` | `updated_at` | `DateTime?` | |
| `UpdatedBy` | `updated_by` | `Guid?` | |
| `IsInvalid` | `is_invalid` | `bool` | |

> **重要**：`Seq` 由 `trg_sys_issuereport_feedback_set_seq` 自動遞增；EF `INSERT` 時不設定 `Seq` 或設為 0 並讓 DB 處理（依 trigger 行為：若 NULL 則計算）。

### SysIssuereportStatus（`sys_issuereport_status`）

| C# 屬性 | DB 欄位 |
|---------|---------|
| `StatusCode` | `status_code` (PK) |
| `StatusName` | `status_name` |
| + 標準稽核五欄 | |

### SysIssuereportDailyseq（`sys_issuereport_dailyseq`）

| C# 屬性 | DB 欄位 |
|---------|---------|
| `ReportDate` | `report_date` (PK, DateOnly 或 DateTime) |
| `LastNumber` | `last_number` |
| + 標準稽核五欄 | |

案號產生須在 Transaction 內鎖定當日列並遞增 `LastNumber`。

### SystemModule（`system_module`）

| C# 屬性 | DB 欄位 |
|---------|---------|
| `ModuleId` | `module_id` (PK) |
| `ModuleName` | `module_name` |
| `SystemModuleCode` | `system_module_code` |
| + 標準稽核五欄 | |

## Attribute 範例

```csharp
[Table("sys_issuereport")]
public class SysIssuereport
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("report_number")]
    [StringLength(32)]
    public string? ReportNumber { get; set; }

    [Column("status_code")]
    [StringLength(20)]
    public string StatusCode { get; set; } = string.Empty;

    // ... 其餘欄位
}
```

## 軟刪除與全域篩選

Phase 1：查詢時 Service 層顯式加上 `Where(x => !x.IsInvalid)`。

Phase 5 預留：

```csharp
modelBuilder.Entity<SysIssuereport>()
    .HasQueryFilter(x => !x.IsInvalid);
```

## 案號產生（F-001）

於 `IssueReportCreateService` 內，同一 Transaction：

1. `SELECT ... FROM sys_issuereport_dailyseq WHERE report_date = @today FOR UPDATE`（或等效鎖定）
2. 若無列則 `INSERT` 初始 `last_number = 1`；否則 `last_number += 1`
3. 組裝 `IR-{yyyyMMdd}-{last_number:D3}`
4. `INSERT sys_issuereport`（`status_code = backlog`）

## 時間欄位寫入

| 欄位 | 寫入來源 |
|------|---------|
| `created_at`、`report_at` | `DateTimeHelper.GetCurrentTime()`（F-001 建立） |
| `feedback_at` | `DateTimeHelper.GetCurrentTime()`（F-003 提交） |
| `user_confirmation_at` | `DateTimeHelper.GetCurrentTime()`（F-001 確認） |
| `updated_at` | 任何 UPDATE |

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版 Entity 契約 | — |
