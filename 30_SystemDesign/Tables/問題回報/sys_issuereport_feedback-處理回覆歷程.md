# sys_issuereport_feedback — 處理回覆歷程

> **版本**: 1.2.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-003 v1.7.0

## 資料表說明

存放維運每次於 `/Admin/Edit` 提交成功之狀態變更與處理回覆；支援 `done → in_progress` 重開、`confirm_rejected → in_progress` 再接續等多輪處理之完整追溯。

| 角色 | 說明 |
|------|------|
| **歷程 SSoT** | 本表為每次提交之權威紀錄 |
| **主檔投影** | `sys_issuereport.issue_feedback`、`feedback_at` 為**最新一筆**快取，供 F-001 單欄顯示 |

**寫入時機**（F-003 FR-003）：維運 POST 提交成功後，於同一 Transaction 內 `INSERT` 本表並 `UPDATE` 主檔。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | FK | 應用層上限 | 說明 |
|------|------|------|------|-----|-----------|------|
| id | UUID | N | `gen_random_uuid()` | — | — | 主鍵 |
| issuereport_id | UUID | N | — | `sys_issuereport.id` | — | 所屬回報主檔 |
| seq | INT | N | **自動遞增** | — | — | 案件內序號（1 起算）；**INSERT 不傳**，由 DB trigger 指派 |
| from_status_code | VARCHAR(20) | Y | — | `sys_issuereport_status.status_code` | — | 提交前狀態 |
| to_status_code | VARCHAR(20) | N | — | `sys_issuereport_status.status_code` | — | 提交後狀態 |
| feedback_text | TEXT | Y | — | — | 2000 字 | 本次處理回覆；純狀態變更可 NULL |
| feedback_at | TIMESTAMP | N | `now()` | — | — | 本次提交時間（業務事件） |
| feedback_by | UUID | N | — | — | — | 回覆／處理人員 ID；OAuth 後解析顯示名；Phase 4 前 UI 預設顯示 Admin |
| created_at | TIMESTAMP | N | `now()` | — | — | 資料列建立時間 |
| created_by | UUID | N | — | — | — | 建立者 ID（維運操作者） |
| updated_at | TIMESTAMP | Y | — | — | — | 最後更新時間 |
| updated_by | UUID | Y | — | — | — | 最後更新者 ID |
| is_invalid | BOOLEAN | N | `false` | — | — | 軟刪除標記 |

### 寫入規則（F-003）

| 情境 | `feedback_text` | 是否寫入歷程 |
|------|----------------|-------------|
| 進入 `done`（回覆必填） | 必填 | ✓ |
| `done → closed`、結案（回覆選填） | 可空 | ✓ |
| 純狀態變更（無回覆文字） | NULL | ✓ |
| 同狀態僅更新回覆文字 | 有值 | ✓ |
| 驗證失敗 | — | ✗ |

**`seq` 自動遞增**：`BEFORE INSERT` trigger 依 `issuereport_id` 計算 `COALESCE(MAX(seq), 0) + 1`；應用層／Service **不得手動指定** `seq`。

主檔同步：若 `feedback_text` 非空，更新 `sys_issuereport.issue_feedback`、`feedback_at`；狀態一律更新 `status_code`。

## Create Table SQL

```sql
CREATE TABLE IF NOT EXISTS sys_issuereport_feedback (
    id                  UUID            NOT NULL DEFAULT gen_random_uuid(),
    issuereport_id      UUID            NOT NULL,
    seq                 INT             NOT NULL,
    from_status_code    VARCHAR(20)     NULL,
    to_status_code      VARCHAR(20)     NOT NULL,
    feedback_text       TEXT            NULL,
    feedback_at         TIMESTAMP       NOT NULL DEFAULT now(),
    feedback_by         UUID            NOT NULL,
    created_at          TIMESTAMP       NOT NULL DEFAULT now(),
    created_by          UUID            NOT NULL,
    updated_at          TIMESTAMP       NULL,
    updated_by          UUID            NULL,
    is_invalid          BOOLEAN         NOT NULL DEFAULT false,
    CONSTRAINT pk_sys_issuereport_feedback PRIMARY KEY (id),
    CONSTRAINT fk_sys_issuereport_feedback_report
        FOREIGN KEY (issuereport_id) REFERENCES sys_issuereport (id),
    CONSTRAINT fk_sys_issuereport_feedback_from_status
        FOREIGN KEY (from_status_code) REFERENCES sys_issuereport_status (status_code),
    CONSTRAINT fk_sys_issuereport_feedback_to_status
        FOREIGN KEY (to_status_code) REFERENCES sys_issuereport_status (status_code),
    CONSTRAINT uq_sys_issuereport_feedback_report_seq
        UNIQUE (issuereport_id, seq)
);
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `pk_sys_issuereport_feedback` | `id` | PRIMARY KEY | 主鍵 |
| `uq_sys_issuereport_feedback_report_seq` | `issuereport_id`, `seq` | UNIQUE | 案件內序號唯一 |
| `idx_sys_issuereport_feedback_report_at` | `issuereport_id`, `feedback_at` DESC | INDEX | 歷程列表查詢 |

```sql
CREATE INDEX IF NOT EXISTS idx_sys_issuereport_feedback_report_at
    ON sys_issuereport_feedback (issuereport_id, feedback_at DESC);
```

## `seq` 自動遞增（Trigger）

```sql
CREATE OR REPLACE FUNCTION trg_sys_issuereport_feedback_set_seq()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.seq IS NULL OR NEW.seq <= 0 THEN
        SELECT COALESCE(MAX(f.seq), 0) + 1
        INTO NEW.seq
        FROM sys_issuereport_feedback AS f
        WHERE f.issuereport_id = NEW.issuereport_id;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS sys_issuereport_feedback_set_seq
    ON sys_issuereport_feedback;

CREATE TRIGGER sys_issuereport_feedback_set_seq
    BEFORE INSERT ON sys_issuereport_feedback
    FOR EACH ROW
    EXECUTE FUNCTION trg_sys_issuereport_feedback_set_seq();
```

> 同一 `issuereport_id` 的寫入應在 Transaction 內完成，避免並發競態。

## Insert Example

```sql
-- seq 省略，由 trigger 自動指派為 1、2、3…
INSERT INTO sys_issuereport_feedback (
    issuereport_id, from_status_code, to_status_code,
    feedback_text, feedback_at, feedback_by, created_by
) VALUES (
    'a1b2c3d4-e5f6-7890-abcd-ef1234567890',
    'in_progress',
    'done',
    '已修正選單載入問題，請重新整理頁面確認。',
    now(),
    'b2c3d4e5-f6a7-8901-bcde-f12345678901',
    'b2c3d4e5-f6a7-8901-bcde-f12345678901'
);
```

## JSON Example (camelCase)

```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-123456789012",
  "issuereportId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "seq": 2,
  "fromStatusCode": "done",
  "toStatusCode": "in_progress",
  "feedbackText": "使用者反映仍異常，重新處理中。",
  "feedbackAt": "2026-06-10T14:20:00",
  "feedbackBy": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "createdAt": "2026-06-10T14:20:00",
  "createdBy": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "updatedAt": null,
  "updatedBy": null,
  "isInvalid": false
}
```

## Entity 對照

| DB 表 | Entity 屬性（建議） | DbSet |
|-------|-------------------|-------|
| `sys_issuereport_feedback` | `IssueReportFeedback` | `IssueReportFeedbacks` |

`seq`：Entity 插入時可不賦值（或 `null`／`0`），由 DB trigger 寫入後可 `Reload` 讀回。

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 1.0.0 | 初版；支援多輪處理回覆歷程 | — |
| 2026-06-09 | 1.1.0 | `seq` 改由 DB trigger 依 `issuereport_id` 自動遞增 | — |
| 2026-06-09 | 1.2.0 | 補齊標準稽核欄位五欄 | — |
| 2026-06-10 | 1.3.0 | 新增 `feedback_by`（回覆人員 ID）；UI Phase 4 前顯示 Admin | — |
