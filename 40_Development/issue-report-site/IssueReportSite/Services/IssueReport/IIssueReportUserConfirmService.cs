using IssueReportSite.Models;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 使用者確認服務介面。
/// </summary>
public interface IIssueReportUserConfirmService
{
    /// <summary>
    /// 使用者確認已修復（done → user_confirmed）。
    /// </summary>
    /// <param name="issuereportId">回報主檔 ID。</param>
    /// <param name="actorUserId">操作者 ID。</param>
    /// <param name="confirmationFeedback">使用者確認說明（選填）。</param>
    /// <param name="cancellationToken">取消權杖。</param>
    Task<Result> ConfirmFixedAsync(
        Guid issuereportId,
        Guid actorUserId,
        string? confirmationFeedback = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用者確認尚未修復（done → confirm_rejected）。
    /// </summary>
    /// <param name="issuereportId">回報主檔 ID。</param>
    /// <param name="actorUserId">操作者 ID。</param>
    /// <param name="confirmationFeedback">使用者確認說明（選填）。</param>
    /// <param name="cancellationToken">取消權杖。</param>
    Task<Result> ConfirmNotFixedAsync(
        Guid issuereportId,
        Guid actorUserId,
        string? confirmationFeedback = null,
        CancellationToken cancellationToken = default);
}
