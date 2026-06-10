# system_module — 系統模組主檔

> **版本**: 2.1.0 ｜ **模組**: 問題回報 ｜ **對齊規格**: F-001 v1.3.0、F-002 v1.4.0

## 資料表說明

受影響系統之下拉選項來源。F-001 提交頁、F-002 後台篩選皆唯讀引用。

## 資料表定義

| 欄位 | 型別 | NULL | 預設 | 說明 |
|------|------|------|------|------|
| module_id | UUID | N | `gen_random_uuid()` | 模組識別（PK） |
| module_name | VARCHAR(100) | N | — | 模組顯示名稱（UNIQUE） |
| system_module_code | VARCHAR(50) | N | — | 模組代碼（UNIQUE；FK 被引用端） |
| created_at | TIMESTAMP | N | `now()` | 建立時間 |
| created_by | UUID | N | — | 建立者 ID |
| updated_at | TIMESTAMP | Y | — | 最後更新時間 |
| updated_by | UUID | Y | — | 最後更新者 ID |
| is_invalid | BOOLEAN | N | `false` | 軟刪除標記 |

## Create Table SQL

```sql
CREATE TABLE IF NOT EXISTS system_module (
    module_id           UUID          NOT NULL DEFAULT gen_random_uuid(),
    module_name         VARCHAR(100)  NOT NULL,
    system_module_code  VARCHAR(50)   NOT NULL,
    created_at          TIMESTAMP     NOT NULL DEFAULT now(),
    created_by          UUID          NOT NULL,
    updated_at          TIMESTAMP     NULL,
    updated_by          UUID          NULL,
    is_invalid          BOOLEAN       NOT NULL DEFAULT false,
    CONSTRAINT pk_system_module PRIMARY KEY (module_id)
);

COMMENT ON TABLE system_module IS '系統模組主檔';
COMMENT ON COLUMN system_module.module_id IS '模組唯一識別 (UUID，自動產生)';
COMMENT ON COLUMN system_module.module_name IS '模組名稱';
```

## 索引定義

| 索引名 | 欄位 | 類型 | 說明 |
|--------|------|------|------|
| `pk_system_module` | `module_id` | PRIMARY KEY | 主鍵 |
| `uq_system_module_module_name` | `module_name` | UNIQUE | 名稱唯一 |
| `uq_system_module_system_module_code` | `system_module_code` | UNIQUE | 代碼唯一 |

```sql
CREATE UNIQUE INDEX IF NOT EXISTS uq_system_module_module_name
    ON system_module (module_name);

CREATE UNIQUE INDEX IF NOT EXISTS uq_system_module_system_module_code
    ON system_module (system_module_code);
```

## Insert Example

```sql
INSERT INTO system_module (module_name, system_module_code, created_by) VALUES
    ('企業入口網站', 'EIP', '00000000-0000-0000-0000-000000000000')
ON CONFLICT DO NOTHING;
```

## JSON Example (camelCase)

```json
{
  "moduleId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "moduleName": "企業入口網站",
  "systemModuleCode": "EIP"
}
```

## Entity 對照

| DB 欄位 | Entity 屬性 | DbSet |
|---------|--------------|-------|
| `system_module` | `SystemModule` | `SystemModules` |

**legacy**：`IssueReport-Site/40_Development/issue-report-site/IssueReportEntities/Entities/SystemModule.cs`

## 修改歷程

| 日期 | 版本 | 修改內容 | 修改人 |
|------|------|---------|--------|
| 2026-06-09 | 2.0.0 | Rewrite SSoT 完整 Schema | — |
| 2026-06-09 | 2.1.0 | 補齊標準稽核欄位五欄 | — |
