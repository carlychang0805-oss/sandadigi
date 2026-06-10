namespace IssueReportSite.Services.Admin;

using IssueReportSite.Services.IssueReport;

/// <summary>
/// 後台清單篩選條件。
/// </summary>
public class AdminIssueReportFilter
{
    /// <summary>
    /// 系統模組代碼。
    /// </summary>
    public string? SystemModuleCode { get; set; }

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    public string? ReporterName { get; set; }

    /// <summary>
    /// 狀態代碼。
    /// </summary>
    public string? StatusCode { get; set; }
}

/// <summary>
/// 後台篩選下拉選項 DTO。
/// </summary>
public class AdminIssueReportFilterOptionsDto
{
    /// <summary>
    /// 系統模組選項。
    /// </summary>
    public IReadOnlyList<SystemModuleFilterOptionDto> SystemModules { get; init; } = [];

    /// <summary>
    /// 回報人選項。
    /// </summary>
    public IReadOnlyList<string> Reporters { get; init; } = [];

    /// <summary>
    /// 狀態選項。
    /// </summary>
    public IReadOnlyList<StatusFilterOptionDto> Statuses { get; init; } = [];
}

/// <summary>
/// 系統模組篩選選項。
/// </summary>
public class SystemModuleFilterOptionDto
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

/// <summary>
/// 狀態篩選選項。
/// </summary>
public class StatusFilterOptionDto
{
    /// <summary>
    /// 狀態代碼。
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// 狀態名稱。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 排序值。
    /// </summary>
    public int Order { get; init; }
}

/// <summary>
/// 後台清單列 DTO。
/// </summary>
public class AdminIssueReportListRowDto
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
    /// 系統模組名稱。
    /// </summary>
    public string SystemModuleName { get; init; } = string.Empty;

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    public string ReporterName { get; init; } = string.Empty;

    /// <summary>
    /// 狀態代碼。
    /// </summary>
    public string StatusCode { get; init; } = string.Empty;

    /// <summary>
    /// 狀態顯示名稱。
    /// </summary>
    public string StatusName { get; init; } = string.Empty;

    /// <summary>
    /// 回報時間。
    /// </summary>
    public DateTime ReportAt { get; init; }

    /// <summary>
    /// 排序用狀態順序。
    /// </summary>
    public int StatusOrder { get; init; }
}

/// <summary>
/// Admin Edit 頁載入 DTO。
/// </summary>
public class AdminEditIssueReportDto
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
    /// 系統模組名稱。
    /// </summary>
    public string SystemModuleName { get; init; } = string.Empty;

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    public string ReporterName { get; init; } = string.Empty;

    /// <summary>
    /// 問題描述。
    /// </summary>
    public string IssueDescription { get; init; } = string.Empty;

    /// <summary>
    /// 目前狀態代碼。
    /// </summary>
    public string StatusCode { get; init; } = string.Empty;

    /// <summary>
    /// 目前狀態名稱。
    /// </summary>
    public string StatusName { get; init; } = string.Empty;

    /// <summary>
    /// 回報時間。
    /// </summary>
    public DateTime ReportAt { get; init; }

    /// <summary>
    /// 最新回覆。
    /// </summary>
    public string? IssueFeedback { get; init; }

    /// <summary>
    /// 最新回覆時間。
    /// </summary>
    public DateTime? FeedbackAt { get; init; }

    /// <summary>
    /// 回覆歷程。
    /// </summary>
    public IReadOnlyList<FeedbackHistoryRowDto> FeedbackHistory { get; init; } = [];

    /// <summary>
    /// 可選目標狀態。
    /// </summary>
    public IReadOnlyList<StatusFilterOptionDto> TargetStatusOptions { get; init; } = [];
}

/// <summary>
/// Admin Edit POST 請求。
/// </summary>
public class AdminEditSubmitRequest
{
    /// <summary>
    /// 回報主檔 ID。
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 目標狀態代碼。
    /// </summary>
    public string TargetStatusCode { get; set; } = string.Empty;

    /// <summary>
    /// 本次處理回覆。
    /// </summary>
    public string? FeedbackText { get; set; }
}
