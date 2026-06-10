using IssueReportSite.Models;

namespace IssueReportSite.Services.Admin;

/// <summary>
/// 維運處理回覆更新服務介面。
/// </summary>
public interface IUpdateFeedbackService
{
    /// <summary>
    /// 維運提交狀態變更與處理回覆。
    /// </summary>
    Task<Result> SubmitAsync(
        AdminEditSubmitRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default);
}
