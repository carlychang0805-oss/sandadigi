# IssueReport — 路由地圖

> **版本**: 1.0.0 ｜ **對齊規格**: F-001 v1.2.0、F-002 v1.3.0、F-003 v1.5.0

## 目標路由（Rewrite Spec）

### User 區（F-001）

| 路由 | Razor 路徑 | Query 參數 | 說明 |
|------|-----------|-----------|------|
| `/User/Index` | `Pages/User/Index` | — | 問題提交 |
| `/User/Status` | `Pages/User/Status` | `ReportNumber`, `PageIndex` | 案號查詢 + 分頁清單 |
| `/User/Details` | `Pages/User/Details` | `id` 或 `reportNumber` | 詳細（唯讀） |

### Admin 區（F-002、F-003）

| 路由 | Razor 路徑 | Query 參數 | 說明 |
|------|-----------|-----------|------|
| `/Admin/Index` | `Pages/Admin/Index` | `FilterSystemModuleCode`, `FilterReporterName`, `FilterStatusCode`, `PageIndex` | 後台清單 |
| `/Admin/Edit/{id}` | `Pages/Admin/Edit` | — | 合併頁：上區唯讀 + 下區可編；POST 成功 PRG 回同頁 |

## 頁面導覽

```mermaid
flowchart LR
    UserIndex["/User/Index"] --> UserStatus["/User/Status"]
    UserStatus --> UserDetails["/User/Details"]
    AdminIndex["/Admin/Index"] --> AdminEdit["/Admin/Edit/id"]
    AdminEdit -->|"POST PRG"| AdminEdit
    AdminEdit --> AdminIndex
```

## Legacy → 目標路由對照

| Legacy（IssueReport-Site 現行） | 目標（Rewrite Spec） | 備註 |
|--------------------------------|---------------------|------|
| `/Index` | `/User/Index` | 問題回報 |
| `/Status` | `/User/Status` | 狀態查詢 |
| `/Details` | `/User/Details` | 詳細頁 |
| `/Admin/IssueReport/Index` | `/Admin/Index` | 後台清單 |
| `/Admin/IssueReport/Form/Edit/{id}` | `/Admin/Edit/{id}` | 處理合併頁 |

## UI 欄位契約

逐頁欄位矩陣與 `data-testid` 見各 Spec §5：

- F-001 §5.1～5.3
- F-002 §5.1
- F-003 §5.1～5.3

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 1.0.0 | 初版；Rewrite SSoT | — |
