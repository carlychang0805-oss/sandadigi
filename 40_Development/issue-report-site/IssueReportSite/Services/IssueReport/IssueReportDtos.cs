namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 案號查詢結果 DTO。
/// </summary>
public class IssueReportQueryResultDto
{
    /// <summary>
    /// 回報主檔 ID。
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// 案號。
    /// </summary>
    public string ReportNumber { get; init; } = string.Empty;

    /// <summary>
    /// 狀態代碼。
    /// </summary>
    public string StatusCode { get; init; } = string.Empty;

    /// <summary>
    /// 狀態顯示名稱。
    /// </summary>
    public string StatusName { get; init; } = string.Empty;

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    public string ReporterName { get; init; } = string.Empty;

    /// <summary>
    /// 問題描述。
    /// </summary>
    public string IssueDescription { get; init; } = string.Empty;

    /// <summary>
    /// 處理回覆。
    /// </summary>
    public string? IssueFeedback { get; init; }

    /// <summary>
    /// 回報時間。
    /// </summary>
    public DateTime ReportAt { get; init; }
}

/// <summary>
/// 清單列 DTO。
/// </summary>
public class IssueReportListRowDto
{
    /// <summary>
    /// 回報主檔 ID。
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// 案號。
    /// </summary>
    public string ReportNumber { get; init; } = string.Empty;

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    public string ReporterName { get; init; } = string.Empty;

    /// <summary>
    /// 狀態顯示名稱。
    /// </summary>
    public string StatusName { get; init; } = string.Empty;

    /// <summary>
    /// 狀態代碼。
    /// </summary>
    public string StatusCode { get; init; } = string.Empty;

    /// <summary>
    /// 回報時間。
    /// </summary>
    public DateTime ReportAt { get; init; }
}

/// <summary>
/// 詳細頁 DTO。
/// </summary>
public class IssueReportDetailDto
{
    /// <summary>
    /// 回報主檔 ID。
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// 案號。
    /// </summary>
    public string ReportNumber { get; init; } = string.Empty;

    /// <summary>
    /// 狀態代碼。
    /// </summary>
    public string StatusCode { get; init; } = string.Empty;

    /// <summary>
    /// 狀態顯示名稱。
    /// </summary>
    public string StatusName { get; init; } = string.Empty;

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    public string ReporterName { get; init; } = string.Empty;

    /// <summary>
    /// 系統模組名稱。
    /// </summary>
    public string SystemModuleName { get; init; } = string.Empty;

    /// <summary>
    /// 問題描述。
    /// </summary>
    public string IssueDescription { get; init; } = string.Empty;

    /// <summary>
    /// 處理回覆。
    /// </summary>
    public string? IssueFeedback { get; init; }

    /// <summary>
    /// 回報時間。
    /// </summary>
    public DateTime ReportAt { get; init; }

    /// <summary>
    /// 建立時間。
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// 使用者確認時間。
    /// </summary>
    public DateTime? UserConfirmationAt { get; init; }

    /// <summary>
    /// 回覆歷程。
    /// </summary>
    public IReadOnlyList<FeedbackHistoryRowDto> FeedbackHistory { get; init; } = [];
}

/// <summary>
/// 回覆歷程列 DTO。
/// </summary>
public class FeedbackHistoryRowDto
{
    /// <summary>
    /// 序號。
    /// </summary>
    public int Seq { get; init; }

    /// <summary>
    /// 提交前狀態名稱（使用者可見）。
    /// </summary>
    public string? FromStatusName { get; init; }

    /// <summary>
    /// 提交後狀態名稱（使用者可見）。
    /// </summary>
    public string ToStatusName { get; init; } = string.Empty;

    /// <summary>
    /// 回覆文字。
    /// </summary>
    public string? FeedbackText { get; init; }

    /// <summary>
    /// 提交時間。
    /// </summary>
    public DateTime FeedbackAt { get; init; }

    /// <summary>
    /// 處理人員顯示名稱。
    /// </summary>
    public string HandlerName { get; init; } = string.Empty;
}

/// <summary>
/// 系統模組下拉選項 DTO。
/// </summary>
public class SystemModuleOptionDto
{
    /// <summary>
    /// 模組代碼。
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// 模組名稱。
    /// </summary>
    public string Name { get; init; } = string.Empty;
}
