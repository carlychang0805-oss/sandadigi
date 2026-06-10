namespace IssueReportSite.Helpers;

/// <summary>
/// 回覆歷程顯示輔助（處理人員名稱；Phase 4 OAuth 前固定 Admin）。
/// </summary>
public static class IssueReportFeedbackDisplayHelper
{
    /// <summary>
    /// 取得處理人員顯示名稱。
    /// </summary>
    /// <param name="feedbackBy">回覆人員 ID（feedback_by）。</param>
    /// <returns>使用者可見名稱。</returns>
    public static string GetHandlerDisplayName(Guid feedbackBy) =>
        "Admin";
}
