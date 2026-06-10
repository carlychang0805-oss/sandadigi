using IssueReportSite.Models;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 問題回報建立服務介面。
/// </summary>
public interface IIssueReportCreateService
{
    /// <summary>
    /// 建立問題回報並產生案號。
    /// </summary>
    /// <param name="reporterName">回報人姓名。</param>
    /// <param name="systemModuleCode">系統模組代碼。</param>
    /// <param name="issueDescription">問題描述。</param>
    /// <param name="actorUserId">操作者 ID。</param>
    /// <param name="cancellationToken">取消權杖。</param>
    /// <returns>新建主檔 ID 與案號訊息。</returns>
    Task<Result<(Guid Id, string ReportNumber)>> CreateAsync(
        string reporterName,
        string systemModuleCode,
        string issueDescription,
        Guid actorUserId,
        CancellationToken cancellationToken = default);
}
