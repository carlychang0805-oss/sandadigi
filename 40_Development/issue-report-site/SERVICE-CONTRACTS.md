# IssueReport — Service 契約

> **模式**：所有方法回傳 `Result` 或 `Result<T>`；禁止向 PageModel 拋例外。  
> **對齊**：F-001～F-003 功能需求、`error-handling-standards`

## 錯誤碼一覽

| 代碼 | 說明 | 來源 Spec |
|------|------|----------|
| `IR-FEEDBACK-001` | 進入 `done` 時處理回覆必填 | F-003 FR-003 |
| `IR-FEEDBACK-404` | 找不到回報主檔 | F-003 |
| `IR-STATUS-TRANSITION-001` | 不允許的狀態轉換 | F-003 FR-002 |
| `IR-STATUS-CLOSE-001` | 不允許結案（如 `confirm_rejected → closed`） | F-003 FR-002 |
| `IR-CONFIRM-001` | 非 `done` 狀態不可確認 | F-001 FR-004 |
| `IR-CONFIRM-002` | 已確認過，不可重複操作 | F-001 FR-004 |

---

## IIssueReportCreateService（F-001）

```csharp
/// <summary>
/// 建立問題回報並產生案號。
/// </summary>
Task<Result<Guid>> CreateAsync(
    string reporterName,
    string systemModuleCode,
    string issueDescription,
    Guid actorUserId,
    CancellationToken cancellationToken = default);
```

**行為契約**

- 驗證：姓名 ≤100、描述 ≤4000、模組代碼須存在且 `!IsInvalid`
- 初始 `status_code = IssueReportStatusCode.Backlog`
- Transaction：序號表 + 主檔 INSERT
- 成功回傳新建 `Id`；案號於 DB Save 後 Reload 取得
- `created_by`、`created_at`、`report_at` 使用 `DateTimeHelper` + `actorUserId`

---

## IIssueReportStatusQueryService（F-001）

```csharp
/// <summary>
/// 以案號精確查詢單筆（trim 後比對）。
/// </summary>
Task<Result<IssueReportQueryResultDto>> GetByReportNumberAsync(
    string reportNumber,
    CancellationToken cancellationToken = default);

/// <summary>
/// 分頁清單（建立時間倒序）。
/// </summary>
Task<Result<PaginatedList<IssueReportListRowDto>>> GetPagedListAsync(
    int pageIndex,
    int pageSize,
    CancellationToken cancellationToken = default);

/// <summary>
/// 以 id 或案號取得詳細。
/// </summary>
Task<Result<IssueReportDetailDto>> GetDetailAsync(
    Guid? id,
    string? reportNumber,
    CancellationToken cancellationToken = default);
```

**行為契約**

- 唯讀：`AsNoTracking()` + `!IsInvalid`
- 狀態顯示名稱 JOIN `sys_issuereport_status`，不回傳 raw code 給 UI（DTO 可含顯示名）
- 查無案號：`Result.NotFound` 或 `Result.Failure`（PageModel 顯示警告，非 500）
- 處理回覆無值時 DTO 為 null／空，UI 顯示「—」

---

## ISystemModuleLookupService（F-001、F-002）

```csharp
/// <summary>
/// 取得有效系統模組下拉選項。
/// </summary>
Task<Result<IReadOnlyList<SystemModuleOptionDto>>> GetActiveModulesAsync(
    CancellationToken cancellationToken = default);
```

**行為契約**

- 唯讀；`WHERE is_invalid = false`
- 排序建議依 `module_name`

---

## IIssueReportUserConfirmService（F-001、F-003）

```csharp
/// <summary>
/// 使用者確認已修復（done → user_confirmed）。
/// </summary>
Task<Result> ConfirmFixedAsync(
    Guid issuereportId,
    Guid actorUserId,
    string? confirmationFeedback = null,
    CancellationToken cancellationToken = default);

/// <summary>
/// 使用者確認尚未修復（done → confirm_rejected）。
/// </summary>
Task<Result> ConfirmNotFixedAsync(
    Guid issuereportId,
    Guid actorUserId,
    string? confirmationFeedback = null,
    CancellationToken cancellationToken = default);
```

**行為契約**

- 前置：`status_code == Done`；否則 `IR-CONFIRM-001`
- 已為 `user_confirmed` 或 `confirm_rejected`：`IR-CONFIRM-002`
- 寫入 `status_code`、`user_confirmation_at`、`updated_at`、`updated_by`
- 可選 `confirmationFeedback`（≤2000 字）；有填寫時 append `sys_issuereport_feedback`
- 轉換驗證委派 `IssueStatusWorkflow`（回報者路徑）

---

## IAdminIssueReportQueryService（F-002）

```csharp
/// <summary>
/// 取得篩選下拉選項（系統、回報人 distinct、七態狀態）。
/// </summary>
Task<Result<AdminIssueReportFilterOptionsDto>> GetFilterOptionsAsync(
    CancellationToken cancellationToken = default);

/// <summary>
/// 篩選 + 分頁清單（Workflow 排序 → created_at 降序）。
/// </summary>
Task<Result<PaginatedList<AdminIssueReportListRowDto>>> QueryPagedAsync(
    AdminIssueReportFilter filter,
    int pageIndex,
    int pageSize,
    CancellationToken cancellationToken = default);

/// <summary>
/// 載入 Admin/Edit 合併頁資料（含回覆歷程）。
/// </summary>
Task<Result<AdminEditIssueReportDto>> GetForEditAsync(
    Guid id,
    CancellationToken cancellationToken = default);
```

**行為契約**

- 清單排序：第一鍵 `IssueStatusWorkflow.GetOrder(status)`；第二鍵 `created_at` DESC
- 篩選：各條件可空；精確比對
- `GetForEditAsync`：含 `sys_issuereport_feedback` 依 `seq` 升序
- 清單「回報時間」顯示 `report_at`（fallback `created_at`）

---

## IUpdateFeedbackService（F-003）

```csharp
/// <summary>
/// 維運提交狀態變更與處理回覆。
/// </summary>
Task<Result> SubmitAsync(
    AdminEditSubmitRequest request,
    Guid actorUserId,
    CancellationToken cancellationToken = default);
```

**`AdminEditSubmitRequest` 建議欄位**

| 欄位 | 說明 |
|------|------|
| `Id` | 回報主檔 id |
| `TargetStatusCode` | 目標狀態 |
| `FeedbackText` | 本次回覆（可空，依規則） |

**行為契約**

1. 載入主檔（追蹤模式）；查無 → `IR-FEEDBACK-404`
2. `IssueStatusWorkflow.ValidateMaintenanceTransition(from, to)`；失敗 → `IR-STATUS-TRANSITION-001` 或 `IR-STATUS-CLOSE-001`
3. 若「進入 done」：`FeedbackText` 必填 → `IR-FEEDBACK-001`
4. `done → closed`、`user_confirmed → closed`：回覆選填
5. **Transaction**：
   - `INSERT sys_issuereport_feedback`（不傳 `seq`）
   - `UPDATE sys_issuereport`：`status_code`；若 `FeedbackText` 非空則更新 `issue_feedback`、`feedback_at`
   - `updated_at`、`updated_by`
6. 禁止寫入 `user_confirmed`、`confirm_rejected`（僅 F-001 UserConfirmService）

---

## DTO 命名建議

| DTO | 用途 |
|-----|------|
| `IssueReportQueryResultDto` | Status 結果卡 |
| `IssueReportListRowDto` | User 清單列 |
| `IssueReportDetailDto` | Details 頁 |
| `SystemModuleOptionDto` | 下拉 `{ Code, Name }` |
| `AdminIssueReportFilter` | Index 篩選綁定 |
| `AdminIssueReportFilterOptionsDto` | 篩選下拉來源 |
| `AdminIssueReportListRowDto` | Admin 清單列 |
| `AdminEditIssueReportDto` | Edit 頁載入（含歷程列） |
| `FeedbackHistoryRowDto` | 歷程單列 |
| `AdminEditSubmitRequest` | Edit POST 輸入 |

---

## 系統使用者 ID（Phase 4 前）

```csharp
public static readonly Guid SystemActorId =
    Guid.Parse("00000000-0000-0000-0000-000000000000");
```

PageModel 在無登入脈絡時傳入 `SystemActorId` 作為 `actorUserId`。

---

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版 Service 契約 | — |
