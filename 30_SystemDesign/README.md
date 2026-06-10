# IssueReport — 30_SystemDesign

> **SSoT**：本目錄為 IssueReport 系統設計唯一來源。對應規格：F-001 v1.3.0、F-002 v1.4.0、F-003 v1.7.0。

## 目錄

| 路徑 | 說明 |
|------|------|
| [Tables/問題回報/問題回報資料表關聯.md](Tables/問題回報/問題回報資料表關聯.md) | ER、FK、讀寫責任、案號流程 |
| [Tables/問題回報/sys_issuereport-問題回報主檔.md](Tables/問題回報/sys_issuereport-問題回報主檔.md) | 回報主檔 |
| [Tables/問題回報/sys_issuereport_feedback-處理回覆歷程.md](Tables/問題回報/sys_issuereport_feedback-處理回覆歷程.md) | 處理回覆歷程（1:N） |
| [Tables/問題回報/sys_issuereport_status-問題狀態.md](Tables/問題回報/sys_issuereport_status-問題狀態.md) | 狀態主檔（七態） |
| [Tables/問題回報/system_module-系統模組.md](Tables/問題回報/system_module-系統模組.md) | 系統模組下拉 |
| [Tables/問題回報/sys_issuereport_dailyseq-每日序號.md](Tables/問題回報/sys_issuereport_dailyseq-每日序號.md) | 案號序號 |
| [Sitemaps/issue-report-routes.md](Sitemaps/issue-report-routes.md) | User/Admin 路由與 Query |
| [../40_Development/](../40_Development/) | DDL 腳本、Entity／Service 開發契約 |
| [../40_Development/db-scripts/](../40_Development/db-scripts/) | migrate／verify SQL |
| [../40_Development/issue-report-site/](../40_Development/issue-report-site/) | 方案結構、產出檔案對照 |

## 功能 × 資料對照

| Spec | 主要讀寫表 | UI 契約 |
|------|-----------|---------|
| F-001 | `sys_issuereport`（寫/讀）、`sys_issuereport_status`、`system_module`、`sys_issuereport_dailyseq` | Spec §5 欄位矩陣 |
| F-002 | `sys_issuereport`、`sys_issuereport_status`、`system_module`（唯讀） | Spec §5.1 + Sitemaps |
| F-003 | `sys_issuereport`（寫）、`sys_issuereport_feedback`（讀寫）、`sys_issuereport_status`（唯讀） | Spec §5.1～5.3 |

## Phase 邊界

Phase 1 維持 `public` schema；五表已補齊標準稽核欄位（`database-coding-standards` §2.1）。`sanjeou` schema 遷移見各表「Phase 5 升級預留」。

## UIUX

本階段不另建高像真稿；欄位契約與 `data-testid` 以各 Spec **§5 功能畫面配置** 為準。
