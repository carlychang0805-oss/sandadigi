using IssueReportSite.Enums;
using IssueReportSite.Helpers;

namespace IssueReportSite.Helpers;

/// <summary>
/// 前台狀態相關 UI 輔助。
/// </summary>
public static class IssueReportStatusUiHelper
{
    /// <summary>
    /// 取得使用者可見的狀態顯示名稱（內部「待整理」不對外顯示）。
    /// </summary>
    /// <param name="statusCode">狀態代碼。</param>
    /// <param name="statusName">狀態主檔顯示名稱。</param>
    /// <returns>使用者可見狀態名稱。</returns>
    public static string GetUserFacingStatusName(string? statusCode, string? statusName)
    {
        if (!string.IsNullOrWhiteSpace(statusCode)
            && IssueReportStatusCodeMapper.TryParse(statusCode, out var status)
            && status == IssueReportStatusCode.Backlog)
        {
            return "待處理";
        }

        return string.IsNullOrWhiteSpace(statusName) ? "—" : statusName;
    }

    /// <summary>
    /// 取得使用者可見狀態的 Badge 樣式（backlog 對外視同待處理）。
    /// </summary>
    /// <param name="statusCode">狀態代碼。</param>
    /// <returns>Badge CSS class。</returns>
    public static string GetUserFacingBadgeClass(string? statusCode)
    {
        if (!string.IsNullOrWhiteSpace(statusCode)
            && IssueReportStatusCodeMapper.TryParse(statusCode, out var status)
            && status == IssueReportStatusCode.Backlog)
        {
            return "badge text-bg-danger";
        }

        return GetBadgeClass(null, statusCode);
    }

    /// <summary>
    /// 是否顯示使用者確認按鈕。
    /// </summary>
    /// <param name="statusCode">狀態代碼。</param>
    /// <returns>是否顯示。</returns>
    public static bool ShowConfirmButtons(string statusCode) =>
        IssueReportStatusCodeMapper.TryParse(statusCode, out var status)
        && IssueStatusWorkflow.IsAwaitingUserConfirm(status);

    /// <summary>
    /// Admin Edit 是否唯讀。
    /// </summary>
    /// <param name="statusCode">狀態代碼。</param>
    /// <returns>是否唯讀。</returns>
    public static bool IsAdminEditReadOnly(string statusCode) =>
        IssueReportStatusCodeMapper.TryParse(statusCode, out var status)
        && status == IssueReportStatusCode.Closed;

    /// <summary>
    /// 取得狀態 Bootstrap Badge 樣式 class。
    /// </summary>
    /// <param name="statusName">狀態顯示名稱。</param>
    /// <param name="statusCode">狀態代碼。</param>
    /// <returns>Badge CSS class。</returns>
    public static string GetBadgeClass(string? statusName, string? statusCode = null)
    {
        if (!string.IsNullOrWhiteSpace(statusCode)
            && IssueReportStatusCodeMapper.TryParse(statusCode, out var status))
        {
            return status switch
            {
                IssueReportStatusCode.Backlog => "badge text-bg-secondary",
                IssueReportStatusCode.Pending => "badge text-bg-danger",
                IssueReportStatusCode.InProgress => "badge text-bg-orange",
                IssueReportStatusCode.Done => "badge text-bg-info",
                IssueReportStatusCode.UserConfirmed => "badge text-bg-success",
                IssueReportStatusCode.ConfirmRejected => "badge text-bg-warning",
                IssueReportStatusCode.Closed => "badge text-bg-dark",
                _ => "badge text-bg-secondary"
            };
        }

        return statusName switch
        {
            "待整理" => "badge text-bg-secondary",
            "待處理" => "badge text-bg-danger",
            "處理中" => "badge text-bg-orange",
            "已完成（待確認）" or "已完成" => "badge text-bg-info",
            "使用者已確認" => "badge text-bg-success",
            "確認未通過" => "badge text-bg-warning",
            "已結案" => "badge text-bg-dark",
            _ => "badge text-bg-secondary"
        };
    }
}
