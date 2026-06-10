# IssueReport — 40_Development

> **SSoT**：本目錄為 IssueReport 重構之**程式與 DDL 實作根目錄**。規格見 `00_SingleSourceOfTruth/`；表結構見 `30_SystemDesign/`。

## 定位

| 項目 | 路徑 |
|------|------|
| **DDL／遷移腳本** | `40_Development/db-scripts/` |
| **ASP.NET 方案（待建）** | `40_Development/issue-report-site/` |
| **規格書** | `../00_SingleSourceOfTruth/01_Functions/Phase1-重構/` |
| **Table Schema** | `../30_SystemDesign/Tables/問題回報/` |
| **路由地圖** | `../30_SystemDesign/Sitemaps/issue-report-routes.md` |

## 目錄結構

```
40_Development/
├── README.md                          ← 本檔
├── db-scripts/
│   ├── README.md
│   ├── migrate-phase1-rewrite-status-and-confirmation.sql
│   └── verify-schema-phase1.sql
└── issue-report-site/
    ├── README.md                      ← 方案總覽與開工順序
    ├── SOLUTION-STRUCTURE.md          ← 專案拓樸、命名空間
    ├── FILE-MAPPING.md                ← F-001～F-003 產出檔案對照
    ├── ENTITY-DESIGN.md               ← Entity／DbContext 契約
    ├── SERVICE-CONTRACTS.md           ← Service 介面與錯誤碼
    └── WORKFLOW-AND-ENUMS.md          ← 七態 Enum 與轉換矩陣
```

## 功能 × 實作對照

| Spec | 版本 | 主要程式路徑 | 主要資料表 |
|------|------|-------------|-----------|
| F-001 問題回報前台 | v1.3.0 | `Pages/User/*`、`Services/IssueReport/*` | `sys_issuereport`、`system_module`、`sys_issuereport_dailyseq` |
| F-002 問題管理後台 | v1.4.0 | `Pages/Admin/Index`、`Services/Admin/*` | `sys_issuereport`（讀） |
| F-003 問題處理流程 | v1.7.0 | `Pages/Admin/Edit`、`Services/Admin/*`、`Services/IssueReport/*` | `sys_issuereport`、`sys_issuereport_feedback` |

## 開工順序（建議）

1. **資料庫**：執行 `db-scripts/migrate-phase1-rewrite-status-and-confirmation.sql` → `verify-schema-phase1.sql` 驗證。
2. **Entity 層**：依 `ENTITY-DESIGN.md` 建立 `IssueReportEntities` 專案與 DbContext。
3. **共用基礎**：依 `WORKFLOW-AND-ENUMS.md` 建立 Enum 與 `IssueStatusWorkflow`。
4. **Service 層**：依 `SERVICE-CONTRACTS.md` 實作並於 `Program.cs` 註冊（Scoped）。
5. **Razor Pages**：依 `FILE-MAPPING.md` 與各 Spec §5 欄位矩陣實作 User／Admin 頁面。
6. **編譯驗證**：`dotnet build` 無錯誤後，依各 Spec §7 測試案例驗收。

## Phase 邊界

| Phase | 範圍 | 本目錄狀態 |
|-------|------|-----------|
| Phase 1（重構） | 七態 Workflow、User/Admin 路由、五表 `public` schema | **本階段** |
| Phase 4 | EIP OAuth、`[Authorize]`、`ICookieService` | 規格預留，不實作 |
| Phase 5 | `sanjeou` schema 遷移、全域軟刪除 QueryFilter | 規格預留，不實作 |

## 編碼規範（摘要）

- C#／Razor：`.cursor/rules/asp-net-coding-standards.mdc`
- Service：`Result<T>`、Transaction、軟刪除過濾
- 時間：`EIPLib.Helpers.DateTimeHelper`（persisted 欄位）
- 狀態碼：Enum，禁止魔法字串（`IssueReportStatusCode`）
- PageModel：`// <spec-ref>F-XXX</spec-ref>`、`// <last-sync>YYYY-MM-DD`
- 模板偏離：前台／後台非標準 Index/Form CRUD，PR 須登記 `INST-SUBSYSTEM-INDEX-FORM-001` 例外

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版；補足 40 開發文件結構（不依賴 legacy Site） | — |
