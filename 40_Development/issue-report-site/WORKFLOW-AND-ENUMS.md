# IssueReport — 狀態 Enum 與 Workflow

> **SSoT 業務規則**：F-003 §1.3、FR-002、FR-005  
> **放置位置**：`IssueReportSite/Enums/`、`IssueReportSite/Helpers/`

## IssueReportStatusCode（Enum）

放置於模組專案 `Enums/`（僅 IssueReport 使用，不放 ERPLib）。

```csharp
namespace IssueReportSite.Enums;

/// <summary>
/// 問題回報狀態代碼（persisted 值）。
/// </summary>
public enum IssueReportStatusCode
{
    Backlog,
    Pending,
    InProgress,
    Done,
    UserConfirmed,
    ConfirmRejected,
    Closed
}
```

### 代碼 ↔ DB 對照

| Enum | persisted 字串 | 顯示名稱 |
|------|---------------|---------|
| `Backlog` | `backlog` | 待整理 |
| `Pending` | `pending` | 待處理 |
| `InProgress` | `in_progress` | 處理中 |
| `Done` | `done` | 已完成（待確認） |
| `UserConfirmed` | `user_confirmed` | 使用者已確認 |
| `ConfirmRejected` | `confirm_rejected` | 確認未通過 |
| `Closed` | `closed` | 已結案 |

### 讀寫邊界

- **寫入 DB**：`statusCode.ToString().ToLowerInvariant()` 或集中擴充方法 `ToPersistedCode()`
- **讀取 DB**：`Enum.Parse` 或 `TryParse` 集中於 `IssueReportStatusCodeMapper`
- **禁止** Service／PageModel 直接比對 `"done"` 等字串常值

### 顯示名稱

UI 顯示須來自 `sys_issuereport_status.status_name` 或靜態對照類別，**禁止** UI 直接顯示 raw code。

---

## IssueStatusWorkflow

```csharp
// IssueReportSite/Helpers/IssueStatusWorkflow.cs
public static class IssueStatusWorkflow
{
  public static int GetOrder(IssueReportStatusCode status);
  public static bool IsAwaitingUserConfirm(IssueReportStatusCode status);
  public static bool IsUserConfirmed(IssueReportStatusCode status);
  public static bool IsConfirmRejected(IssueReportStatusCode status);
  public static bool IsClosed(IssueReportStatusCode status);

  /// <summary>
  /// 判定「進入 done」時回覆是否必填（目標為 Done 且目前非 Done）。
  /// </summary>
  public static bool RequiresFeedbackOnTransition(
      IssueReportStatusCode from,
      IssueReportStatusCode to);

  /// <summary>
  /// 維運路徑轉換驗證。
  /// </summary>
  public static Result ValidateMaintenanceTransition(
      IssueReportStatusCode from,
      IssueReportStatusCode to);

  /// <summary>
  /// 回報者路徑（僅 done → user_confirmed | confirm_rejected）。
  /// </summary>
  public static Result ValidateReporterConfirmTransition(
      IssueReportStatusCode from,
      IssueReportStatusCode to);
}
```

### GetOrder（清單／下拉排序）

| 狀態 | Order |
|------|-------|
| Backlog | 0 |
| Pending | 1 |
| InProgress | 2 |
| Done | 3 |
| UserConfirmed | 4 |
| ConfirmRejected | 4 |
| Closed | 5 |

同序 4 時，清單第二排序鍵：`created_at` DESC（或 `user_confirmation_at`，實作擇一並於 PR 註明）。

---

## 維運轉換矩陣（ValidateMaintenanceTransition）

| 從＼到 | Pending | InProgress | Done | Closed | Backlog |
|--------|---------|------------|------|--------|---------|
| Backlog | ✓ | ✗ | ✗ | ✗ | — |
| Pending | — | ✓ | ✗ | ✗ | ✗ |
| InProgress | ✗ | —（同狀態更新回覆允許） | ✓ | ✗ | ✗ |
| Done | ✗ | ✓（重開） | — | **✓** | ✗ |
| UserConfirmed | ✗ | ✗ | ✗ | ✓ | ✗ |
| ConfirmRejected | ✗ | **✓（接續處理）** | **✓** | ✗ | ✗ |
| Closed | ✗ | ✗ | ✗ | — | ✗ |

**特別規則**

- `confirm_rejected → pending`：**禁止**（`IR-STATUS-TRANSITION-001`）
- `confirm_rejected → closed`：**禁止**（`IR-STATUS-CLOSE-001`）
- `closed` 終態：禁止任何離開
- 維運**不得**寫入 `user_confirmed`、`confirm_rejected`
- 同狀態僅更新回覆：非終態允許

---

## 回報者轉換矩陣（ValidateReporterConfirmTransition）

僅當 `from == Done`：

| 到 | 允許 |
|----|------|
| UserConfirmed | ✓ |
| ConfirmRejected | ✓ |
| 其他 | ✗ |

---

## Admin/Edit 狀態下拉過濾（FR-001 UI 契約）

載入 Edit 頁時，依**目前狀態**過濾可選目標：

| 目前狀態 | 下拉可選（摘要） |
|---------|----------------|
| backlog | pending（及 Workflow 允許者） |
| pending | in_progress |
| in_progress | done |
| done | in_progress（重開）、**closed**；**不含** user_confirmed／confirm_rejected |
| user_confirmed | **closed** |
| confirm_rejected | **in_progress**、**done** |
| closed | （下區唯讀，無可選） |

---

## RequiresFeedbackOnTransition

```text
目標 == Done AND 目前 != Done  → 回覆必填（IR-FEEDBACK-001）
done → closed                   → 回覆選填
user_confirmed → closed         → 回覆選填
```

---

## 狀態流（參考）

```mermaid
stateDiagram-v2
    [*] --> backlog: F-001 提交
    backlog --> pending: 維運
    pending --> in_progress: 維運
    in_progress --> done: 維運 + 回覆必填
    done --> user_confirmed: F-001 確認已修復
    done --> confirm_rejected: F-001 尚未修復
    done --> in_progress: 維運重開
    done --> closed: 維運直接結案
    user_confirmed --> closed: 維運結案
    confirm_rejected --> in_progress: 維運接續
    confirm_rejected --> done: 維運再標待確認
```

---

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版 Enum／Workflow 契約 | — |
