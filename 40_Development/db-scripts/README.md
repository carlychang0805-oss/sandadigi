# IssueReport — 資料庫腳本

> **SSoT 表結構**：`../../30_SystemDesign/Tables/問題回報/`  
> **對齊規格**：F-001 v1.3.0、F-002 v1.4.0、F-003 v1.7.0

## 腳本清單

| 檔案 | 用途 | 可重複執行 |
|------|------|-----------|
| `bootstrap-phase1-empty-db.sql` | **空 DB 首次建置**：五表 CREATE、pgcrypto、七態與模組種子 | ✓ Idempotent |
| `migrate-phase1-rewrite-status-and-confirmation.sql` | Phase 1 遷移：表名正規化、新欄位、歷程表、稽核欄位、七態種子 | ✓ Idempotent |
| `migrate-phase2-feedback-by.sql` | Phase 2：`sys_issuereport_feedback.feedback_by`（回覆人員 ID） | ✓ Idempotent |
| `verify-schema-phase1.sql` | 遷移後驗證查詢（欄位、七態、五表稽核） | ✓ 唯讀 |

## 執行順序

```text
【空 DB（如 feature）】
1. 備份（生產環境必須）
2. psql -f bootstrap-phase1-empty-db.sql
3. psql -f migrate-phase1-rewrite-status-and-confirmation.sql
4. psql -f migrate-phase2-feedback-by.sql
5. psql -f verify-schema-phase1.sql

【已有 legacy 表（issue_reports 等）】
1. 備份
2. psql -f migrate-phase1-rewrite-status-and-confirmation.sql
3. psql -f migrate-phase2-feedback-by.sql
4. psql -f verify-schema-phase1.sql
```

## migrate 腳本章節摘要

| 章節 | 內容 |
|------|------|
| §0a～0c | Legacy 表名遷移：`issue_reports` → `sys_issuereport` 等 |
| §1 | 主檔新增 `user_confirmation_at`、`report_at` |
| §2 | 更新 `done` 顯示名稱為「已完成（待確認）」 |
| §4 | 建立 `sys_issuereport_feedback` 與 `seq` 自動遞增 trigger |
| §5 | 五表補齊標準稽核欄位（`created_by`、`updated_*`、`is_invalid`） |
| §6 | 七態種子 UPSERT |

## 系統 UUID（無操作者脈絡）

Phase 4 前無登入時，稽核回填與種子資料使用：

```text
00000000-0000-0000-0000-000000000000
```

應用層 Service 新建／更新時亦暫用此 UUID，待 OAuth 整合後改為實際使用者 ID。

## verify 驗收要點

執行 `verify-schema-phase1.sql` 後預期：

| 查詢 | 預期 |
|------|------|
| §1 主檔關鍵欄位 | 6 列（`user_confirmation_at`、`report_at`、稽核五欄中之 4 欄於主檔） |
| §2 七態種子 | 7 筆，順序 backlog → closed |
| §3 七態計數 | `status_count = 7` |
| §4 每日序號表 | `sys_issuereport_dailyseq` 存在 |
| §5 歷程表 | `sys_issuereport_feedback` 存在 |
| §6 五表稽核欄位 | 每表 `has_*` 皆為 1 |

## 回滾策略

本腳本**未提供**自動 down 腳本。回滾須依變更前備份還原，或手動逆向：

- 刪除 `sys_issuereport_feedback`（若為新建且無生產資料依賴）
- 移除 `user_confirmation_at`、`report_at`（需評估資料影響）
- 表名還原僅限尚未有其他系統引用新表名時

> 生產部署前須於 staging 完整演練 migrate + verify。

## Schema 邊界

- **Phase 1**：`public` schema（與既有 IssueReport DB 相容）
- **Phase 5**：遷移至 `sanjeou` 另案；見各 Table Schema「Phase 5 升級預留」

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-10 | 1.0.0 | 初版 db-scripts 說明 | — |
