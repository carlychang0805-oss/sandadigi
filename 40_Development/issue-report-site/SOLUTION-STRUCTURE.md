# IssueReport — 方案結構與命名規範

> **對齊**：`asp-net-coding-standards`、`database-coding-standards`、`razor-pages-development-standards`

## 專案劃分

| 專案 | 類型 | 職責 |
|------|------|------|
| `IssueReportSite` | ASP.NET Core Web（Razor Pages） | UI、PageModel、Service 實作、DI |
| `IssueReportEntities` | Class Library | Entity、DbContext；**不含**業務邏輯 |

### 專案參考

```
IssueReportSite
  ├── IssueReportEntities
  ├── EIPLib                    # Result<T>、PaginatedList、DateTimeHelper
  └── （Phase 4 後）EIPShared.UI
```

## 命名空間

| 層級 | 命名空間 | 範例 |
|------|---------|------|
| Web | `IssueReportSite` | `Program.cs` |
| Pages | `IssueReportSite.Pages.User` / `.Admin` | `IndexModel` |
| Services | `IssueReportSite.Services.IssueReport` / `.Admin` | `IssueReportCreateService` |
| Enums | `IssueReportSite.Enums` | `IssueReportStatusCode` |
| Helpers | `IssueReportSite.Helpers` | `IssueStatusWorkflow` |
| Entity | `IssueReportEntities.Entities` | `SysIssuereport` |
| DbContext | `IssueReportEntities` | `IssueReportDbContext` |

## PageModel 規範

### 路由模板

```razor
@* User/Index *@
@page "/User/Index"

@* Admin/Edit *@
@page "/Admin/Edit/{id:guid}"
```

### PageModel 基底

Phase 4 前使用站台自有基底（不強制 `EipPageModelBase`）：

```csharp
public class IssueReportPageModelBase : PageModel
{
    // Phase 4：改繼承 EipPageModelBase 並套用 [Authorize]
}
```

### Handler 命名對照

| 用途 | Handler | 觸發 |
|------|---------|------|
| 頁面載入 | `OnGetAsync` | GET |
| 提交回報 | `OnPostCreateAsync` | User/Index POST |
| 案號查詢 | `OnGetAsync`（Query `ReportNumber`） | User/Status GET |
| 使用者確認 | `OnPostConfirmFixedAsync` / `OnPostConfirmNotFixedAsync` | User/Status、Details POST |
| 後台篩選 | `OnGetAsync`（Filter*） | Admin/Index GET |
| 維運提交 | `OnPostSubmitAsync` | Admin/Edit POST |

### 成功／失敗導向

| 情境 | 行為 |
|------|------|
| User/Index 提交成功 | `RedirectToPage` + `TempData["SuccessMessage"]`（含案號） |
| Admin/Edit 提交成功 | `RedirectToPage("/Admin/Edit", new { id })`（PRG） |
| 驗證失敗 | `return Page()` + ModelState／TempData 錯誤 |
| 查無 id | `RedirectToPage` 回 Index + `TempData["ErrorMessage"]` |

## Service 檔案結構

依職責分檔（Inventory 站台慣例簡化版）：

```
Services/IssueReport/
├── IIssueReportCreateService.cs
├── IssueReportCreateService.cs
├── IIssueReportStatusQueryService.cs
├── IssueReportStatusQueryService.cs
├── ISystemModuleLookupService.cs
├── SystemModuleLookupService.cs
├── IIssueReportUserConfirmService.cs
└── IssueReportUserConfirmService.cs

Services/Admin/
├── IAdminIssueReportQueryService.cs
├── AdminIssueReportQueryService.cs
├── IUpdateFeedbackService.cs
└── UpdateFeedbackService.cs
```

每個 Service 類別頂部：

```csharp
// <spec-ref>F-00X-功能名</spec-ref>
// <last-sync>2026-06-10
```

## 查詢效能契約

| 情境 | 規則 |
|------|------|
| 清單、下拉、詳細（唯讀） | `AsNoTracking()` + `!x.IsInvalid` |
| 編輯前載入、更新前載入 | 禁止 `AsNoTracking()` |
| 清單 | 必須分頁；禁止 `.ToList()` 全載 |
| 多表寫入（Create、Update、Confirm） | `BeginTransactionAsync` |

## UI 模板偏離登記

本站台偏離 `INST-SUBSYSTEM-INDEX-FORM-001` 之項目（PR 必附）：

| 偏離 | 理由 |
|------|------|
| 無標準 Form/Create、Form/Edit/View 三分法 | 前台為公開提交＋查詢；後台為 Index + Edit 合併頁 |
| User 區無 Index 標準「新增」按鈕列 | 提交頁即入口 |
| Admin 無獨立 View 路由 | F-003 v1.5.0 單頁合併檢視與編輯 |

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版 | — |
