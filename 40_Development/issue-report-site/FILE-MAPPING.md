# IssueReport — 產出檔案對照（generated_files）

> **根目錄**：`IssueReport-Rewrite/40_Development/issue-report-site/`  
> **對齊**：F-001～F-003 附錄 B `generated_files`（路徑已改寫為 Rewrite 根目錄）

## F-001 問題回報前台

### Razor Pages

| 檔案 | 路由 | Spec 章節 |
|------|------|----------|
| `IssueReportSite/Pages/User/Index.cshtml` | `/User/Index` | §5.1 |
| `IssueReportSite/Pages/User/Index.cshtml.cs` | — | FR-001 |
| `IssueReportSite/Pages/User/Status.cshtml` | `/User/Status` | §5.2 |
| `IssueReportSite/Pages/User/Status.cshtml.cs` | — | FR-002、FR-003、FR-004 |
| `IssueReportSite/Pages/User/Details.cshtml` | `/User/Details` | §5.3 |
| `IssueReportSite/Pages/User/Details.cshtml.cs` | — | FR-003、FR-004 |

### Services（`Services/IssueReport/`）

| 檔案 | 職責 | FR |
|------|------|-----|
| `IIssueReportCreateService.cs` | 新增回報、案號產生 | FR-001 |
| `IssueReportCreateService.cs` | 實作 | FR-001 |
| `IIssueReportStatusQueryService.cs` | 案號查詢、分頁清單、詳細 | FR-002、FR-003 |
| `IssueReportStatusQueryService.cs` | 實作 | FR-002、FR-003 |
| `ISystemModuleLookupService.cs` | 模組下拉選項 | FR-001 |
| `SystemModuleLookupService.cs` | 實作 | FR-001 |
| `IIssueReportUserConfirmService.cs` | 使用者確認（done 階段） | FR-004 |
| `IssueReportUserConfirmService.cs` | 實作 | FR-004 |

### Models（建議）

| 檔案 | 用途 |
|------|------|
| `Pages/User/Models/CreateIssueReportInput.cs` | 提交表單綁定 |
| `Pages/User/Models/IssueReportListRowVm.cs` | Status 清單列 |
| `Pages/User/Models/IssueReportDetailVm.cs` | Details 詳細 |
| `Pages/User/Models/IssueReportQueryResultVm.cs` | Status 案號查詢結果卡 |

---

## F-002 問題管理後台

### Razor Pages

| 檔案 | 路由 | Spec 章節 |
|------|------|----------|
| `IssueReportSite/Pages/Admin/Index.cshtml` | `/Admin/Index` | §5.1 |
| `IssueReportSite/Pages/Admin/Index.cshtml.cs` | — | FR-001～FR-004 |
| `IssueReportSite/Pages/Admin/Edit.cshtml` | `/Admin/Edit/{id}` | §5.2（上區殼層） |
| `IssueReportSite/Pages/Admin/Edit.cshtml.cs` | — | FR-005；POST 委託 F-003 |

### Services（`Services/Admin/`）

| 檔案 | 職責 | FR |
|------|------|-----|
| `IAdminIssueReportQueryService.cs` | 篩選選項、分頁清單、排序 | FR-001～FR-003 |
| `AdminIssueReportQueryService.cs` | 實作 | FR-001～FR-003 |

### Models（建議）

| 檔案 | 用途 |
|------|------|
| `Pages/Admin/Models/AdminIssueReportFilter.cs` | Index 篩選綁定 |
| `Pages/Admin/Models/AdminIssueReportListRowVm.cs` | Index 清單列 |

---

## F-003 問題處理流程

### Razor Pages（與 F-002 共用 Admin/Edit）

| 檔案 | 區塊 | Spec 章節 |
|------|------|----------|
| `IssueReportSite/Pages/Admin/Edit.cshtml` | 上區唯讀 + 下區可編 | §5.1、§5.2 |
| `IssueReportSite/Pages/Admin/Edit.cshtml.cs` | GET 載入、POST 提交 | FR-001、FR-003 |

### Services

| 檔案 | 路徑 | 職責 | FR |
|------|------|------|-----|
| `IUpdateFeedbackService.cs` | `Services/Admin/` | 狀態轉換、回覆寫入、歷程 append | FR-002、FR-003 |
| `UpdateFeedbackService.cs` | `Services/Admin/` | 實作 | FR-002、FR-003 |
| `IIssueReportUserConfirmService.cs` | `Services/IssueReport/` | 與 F-001 共用 | FR-004 |

### Helpers

| 檔案 | 用途 |
|------|------|
| `Helpers/IssueStatusWorkflow.cs` | 轉換驗證、`GetOrder`、狀態判定 |
| `Enums/IssueReportStatusCode.cs` | 七態 persisted 代碼 |

### Models（建議）

| 檔案 | 用途 |
|------|------|
| `Pages/Admin/Models/AdminEditIssueReportVm.cs` | Edit 合併頁表單 |
| `Pages/Admin/Models/FeedbackHistoryRowVm.cs` | 回覆歷程列 |

---

## Entity 層（`IssueReportEntities/`）

| 檔案 | 對應表 | Schema 文件 |
|------|--------|-------------|
| `Entities/SysIssuereport.cs` | `sys_issuereport` | `sys_issuereport-問題回報主檔.md` |
| `Entities/SysIssuereportFeedback.cs` | `sys_issuereport_feedback` | `sys_issuereport_feedback-處理回覆歷程.md` |
| `Entities/SysIssuereportStatus.cs` | `sys_issuereport_status` | `sys_issuereport_status-問題狀態.md` |
| `Entities/SysIssuereportDailyseq.cs` | `sys_issuereport_dailyseq` | `sys_issuereport_dailyseq-每日序號.md` |
| `Entities/SystemModule.cs` | `system_module` | `system_module-系統模組.md` |
| `IssueReportDbContext.cs` | — | 五表 DbSet、FK、軟刪除篩選（Phase 5） |

---

## 擴充與註冊

| 檔案 | 用途 |
|------|------|
| `Extensions/IssueReportServiceExtensions.cs` | DI 集中註冊 |
| `Program.cs` | 啟動、DbContext、Middleware |

---

## 測試（Phase 1 規劃）

| 類型 | 建議路徑 | 對照 |
|------|---------|------|
| E2E 劇本 | `IssueReport-Rewrite/50_Testing/ad_hoc_runner/`（待建） | F-001 §7、F-002 §7、F-003 §7 |
| 單元測試 | `IssueReportSite.Tests/`（可選） | `IssueStatusWorkflow`、轉換矩陣 |

---

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版；路徑統一至 Rewrite 40_Development | — |
