# IssueReport-Rewrite

IssueReport 功能重構之 **唯一 SSoT 工作區**。

> `IssueReport-Site` 已標記 **Deprecated**；規格、系統設計、DDL、開發文件皆以本目錄為準。

## 定位

| 項目 | 路徑 |
|------|------|
| **規格書** | `IssueReport-Rewrite/00_SingleSourceOfTruth/` |
| **Table Schema / Sitemaps** | `IssueReport-Rewrite/30_SystemDesign/` |
| **DDL 腳本** | `IssueReport-Rewrite/40_Development/db-scripts/` |
| **開發文件／方案規劃** | `IssueReport-Rewrite/40_Development/issue-report-site/` |
| **舊版 Spec（已取代）** | `IssueReport-Site/00_SingleSourceOfTruth/01_Functions/Phase1-核心功能/` |

## 目錄

```
IssueReport-Rewrite/
├── README.md
├── 00_SingleSourceOfTruth/
│   └── 01_Functions/
│       └── Phase1-重構/
│           ├── SPEC-TEMPLATE.md
│           ├── F-001-問題回報前台.spec.md      (Active v1.3.0)
│           ├── F-002-問題管理後台.spec.md      (Active v1.4.0)
│           └── F-003-問題處理流程.spec.md      (Active v1.7.0)
├── 30_SystemDesign/
│   ├── README.md
│   ├── Tables/問題回報/
│   └── Sitemaps/
└── 40_Development/
    ├── README.md
    └── db-scripts/
        ├── README.md
        ├── create-phase1-full.sql
        ├── seed-phase1.sql
        ├── migrate-phase1-rewrite-status-and-confirmation.sql
        └── verify-schema-phase1.sql
```

## 功能對照

| 編號 | 規格 | 路由摘要 |
|------|------|---------|
| F-001 | 問題回報前台 v1.3.0 | `/User/Index`、`/User/Status`、`/User/Details` |
| F-002 | 問題管理後台 v1.4.0 | `/Admin/Index` → `/Admin/Edit/{id}` |
| F-003 | 問題處理流程 v1.7.0 | Admin Edit 合併頁（上唯讀、下可編）；七態 Workflow |

## 規範

- 模版：`#Global/SPEC-TEMPLATE.md` v3.2
- 開工閘門：`#Global/Reference/REF-SSoT-Spec-Engineering-Readiness-Gate.md`
- Table Schema：`database-coding-standards` §8
- Phase 1：`public` schema；五表已含標準稽核欄位；`sanjeou` 遷移另案

## 後續實作銜接

| 項目 | 依賴 | 文件 |
|------|------|------|
| DB 遷移 | migrate + verify 腳本 | `40_Development/db-scripts/README.md` |
| Entity + DbContext | 五表 Schema | `40_Development/issue-report-site/ENTITY-DESIGN.md` |
| 七態 Enum / Workflow | F-003 FR-002 | `40_Development/issue-report-site/WORKFLOW-AND-ENUMS.md` |
| Service 層 | F-001～F-003 | `40_Development/issue-report-site/SERVICE-CONTRACTS.md` |
| Razor Pages | User/Admin 路由 | `40_Development/issue-report-site/FILE-MAPPING.md` |
| 方案建置 | `IssueReport.slnx` | `40_Development/issue-report-site/README.md` |
