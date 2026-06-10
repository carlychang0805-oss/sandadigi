# IssueReport Site — 方案總覽

> **實作根目錄**：`IssueReport-Rewrite/40_Development/issue-report-site/`  
> **對齊規格**：F-001 v1.3.0、F-002 v1.4.0、F-003 v1.7.0

## 方案目標

建立獨立 ASP.NET Core Razor Pages 站台，實作：

- **User 區**（公開）：問題提交、案號查詢、清單瀏覽、詳細頁、`done` 階段使用者確認
- **Admin 區**（Phase 4 前技術上公開）：後台清單篩選分頁、合併處理頁（上區唯讀、下區可編）

## 建議方案拓樸

```
issue-report-site/
├── IssueReport.sln
├── IssueReportSite/                 # Web 專案（Razor Pages）
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Pages/
│   │   ├── User/
│   │   │   ├── Index.cshtml(.cs)    # F-001 提交
│   │   │   ├── Status.cshtml(.cs)   # F-001 查詢 + 清單
│   │   │   └── Details.cshtml(.cs)  # F-001 詳細 + 確認
│   │   └── Admin/
│   │       ├── Index.cshtml(.cs)    # F-002 清單
│   │       └── Edit.cshtml(.cs)     # F-002 殼層 + F-003 處理
│   ├── Services/
│   │   ├── IssueReport/             # F-001、F-003（使用者確認）
│   │   └── Admin/                   # F-002、F-003（維運寫入）
│   ├── Enums/
│   │   └── IssueReportStatusCode.cs
│   ├── Helpers/
│   │   └── IssueStatusWorkflow.cs
│   └── Extensions/
│       └── IssueReportServiceExtensions.cs
└── IssueReportEntities/             # Class Library
    ├── IssueReportDbContext.cs
    └── Entities/
        ├── SysIssuereport.cs
        ├── SysIssuereportFeedback.cs
        ├── SysIssuereportStatus.cs
        ├── SysIssuereportDailyseq.cs
        └── SystemModule.cs
```

詳細檔案對照見 [FILE-MAPPING.md](FILE-MAPPING.md)。

## 路由契約

| 路由 | Razor | Spec |
|------|-------|------|
| `/User/Index` | `Pages/User/Index` | F-001 §5.1 |
| `/User/Status` | `Pages/User/Status` | F-001 §5.2 |
| `/User/Details` | `Pages/User/Details` | F-001 §5.3 |
| `/Admin/Index` | `Pages/Admin/Index` | F-002 §5.1 |
| `/Admin/Edit/{id}` | `Pages/Admin/Edit` | F-003 §5.0～5.3 |

完整 Query 參數見 `../../30_SystemDesign/Sitemaps/issue-report-routes.md`。

## 技術選型

| 項目 | 選擇 | 備註 |
|------|------|------|
| 框架 | ASP.NET Core Razor Pages | 非 WebAPI |
| ORM | EF Core | Phase 1：`public` schema；無 Migration，DDL 由 db-scripts |
| 分頁 | `EIPLib.Models.PaginatedList<T>` | `INST-PAGINATION-001` |
| 結果模式 | `EIPLib.Models.Result` / `Result<T>` | Service 層強制 |
| 時間 | `DateTimeHelper.GetCurrentTime()` | persisted 欄位 |
| Layout | 站台自有 Layout（Phase 4 前） | Bootstrap 5.3 + Bootstrap Icons；`libman.json` 還原 `wwwroot/lib` |

## DI 註冊（Program.cs 摘要）

所有 Service 註冊為 **Scoped**：

```csharp
// IssueReportServiceExtensions.cs
services.AddScoped<IIssueReportCreateService, IssueReportCreateService>();
services.AddScoped<IIssueReportStatusQueryService, IssueReportStatusQueryService>();
services.AddScoped<ISystemModuleLookupService, SystemModuleLookupService>();
services.AddScoped<IIssueReportUserConfirmService, IssueReportUserConfirmService>();
services.AddScoped<IAdminIssueReportQueryService, AdminIssueReportQueryService>();
services.AddScoped<IUpdateFeedbackService, UpdateFeedbackService>();
```

DbContext：

```csharp
services.AddDbContext<IssueReportDbContext>(options =>
    options.UseNpgsql(connectionString));
```

連線字串由環境變數取得，禁止硬編碼。

## 前端靜態資源（Bootstrap 5）

| 項目 | 說明 |
|------|------|
| LibMan | `IssueReportSite/libman.json` |
| Bootstrap | 5.3.3 → `wwwroot/lib/bootstrap/dist/` |
| Bootstrap Icons | 1.11.3 → `wwwroot/lib/bootstrap-icons/` |
| jQuery / Validation | 表單 client-side 驗證 |
| 站台樣式 | `wwwroot/css/site.css`（CSS 變數對齊 UI 規範） |

還原指令（新環境或更新 libman.json 後）：

```powershell
cd IssueReportSite
libman restore
```

若未安裝 LibMan CLI：`dotnet tool install -g Microsoft.Web.LibraryManager.Cli`

## 開工檢查清單

- [ ] DB migrate + verify 通過
- [x] Entity 與 Table Schema 欄位一致（snake_case 映射）
- [x] Enum 七態與 Workflow 矩陣與 F-003 FR-002 一致
- [x] 各 PageModel 含 `spec-ref`／`last-sync`
- [ ] §5 欄位矩陣與 `data-testid` 對齊（基本骨架已建，待 E2E 驗收）
- [x] `dotnet build` 0 errors

## 相關文件

| 文件 | 說明 |
|------|------|
| [SOLUTION-STRUCTURE.md](SOLUTION-STRUCTURE.md) | 命名空間、專案參考、PageModel 基底 |
| [FILE-MAPPING.md](FILE-MAPPING.md) | Spec generated_files 完整路徑 |
| [ENTITY-DESIGN.md](ENTITY-DESIGN.md) | Entity／DbContext 欄位對照 |
| [SERVICE-CONTRACTS.md](SERVICE-CONTRACTS.md) | Service 方法簽章與錯誤碼 |
| [WORKFLOW-AND-ENUMS.md](WORKFLOW-AND-ENUMS.md) | 狀態 Enum 與轉換規則 |

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.1 | 新增 Bootstrap 5 LibMan、site.css UI token、Layout 靜態資源 | — |
| 2026-06-10 | 1.0.0 | 初版方案總覽 | — |
