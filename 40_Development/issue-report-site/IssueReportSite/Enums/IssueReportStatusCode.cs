namespace IssueReportSite.Enums;

/// <summary>
/// 問題回報狀態代碼（persisted 值）。
/// </summary>
public enum IssueReportStatusCode
{
    /// <summary>
    /// 待整理。
    /// </summary>
    Backlog,

    /// <summary>
    /// 待處理。
    /// </summary>
    Pending,

    /// <summary>
    /// 處理中。
    /// </summary>
    InProgress,

    /// <summary>
    /// 已完成（待確認）。
    /// </summary>
    Done,

    /// <summary>
    /// 使用者已確認。
    /// </summary>
    UserConfirmed,

    /// <summary>
    /// 確認未通過。
    /// </summary>
    ConfirmRejected,

    /// <summary>
    /// 已結案。
    /// </summary>
    Closed
}

/// <summary>
/// 問題回報狀態代碼轉換輔助。
/// </summary>
public static class IssueReportStatusCodeMapper
{
    private static readonly Dictionary<IssueReportStatusCode, string> PersistedCodes = new()
    {
        [IssueReportStatusCode.Backlog] = "backlog",
        [IssueReportStatusCode.Pending] = "pending",
        [IssueReportStatusCode.InProgress] = "in_progress",
        [IssueReportStatusCode.Done] = "done",
        [IssueReportStatusCode.UserConfirmed] = "user_confirmed",
        [IssueReportStatusCode.ConfirmRejected] = "confirm_rejected",
        [IssueReportStatusCode.Closed] = "closed"
    };

    private static readonly Dictionary<string, IssueReportStatusCode> CodeLookup =
        PersistedCodes.ToDictionary(kvp => kvp.Value, kvp => kvp.Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 轉為 persisted 字串。
    /// </summary>
    /// <param name="status">狀態列舉。</param>
    /// <returns>DB 狀態代碼。</returns>
    public static string ToPersistedCode(this IssueReportStatusCode status) =>
        PersistedCodes[status];

    /// <summary>
    /// 由 persisted 字串解析狀態。
    /// </summary>
    /// <param name="code">DB 狀態代碼。</param>
    /// <param name="status">解析結果。</param>
    /// <returns>是否解析成功。</returns>
    public static bool TryParse(string? code, out IssueReportStatusCode status)
    {
        if (code is not null && CodeLookup.TryGetValue(code, out status))
        {
            return true;
        }

        status = default;
        return false;
    }

    /// <summary>
    /// 由 persisted 字串解析狀態；失敗時拋出例外。
    /// </summary>
    /// <param name="code">DB 狀態代碼。</param>
    /// <returns>狀態列舉。</returns>
    public static IssueReportStatusCode Parse(string code)
    {
        if (TryParse(code, out var status))
        {
            return status;
        }

        throw new ArgumentException($"未知的狀態代碼：{code}", nameof(code));
    }
}
