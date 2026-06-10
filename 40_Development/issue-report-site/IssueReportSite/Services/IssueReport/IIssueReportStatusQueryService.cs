using IssueReportSite.Models;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 問題回報查詢服務介面。
/// </summary>
public interface IIssueReportStatusQueryService
{
    /// <summary>
    /// 以案號精確查詢單筆。
    /// </summary>
    Task<Result<IssueReportQueryResultDto>> GetByReportNumberAsync(
        string reportNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 分頁清單（建立時間倒序）。
    /// </summary>
    Task<Result<PaginatedList<IssueReportListRowDto>>> GetPagedListAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 以 id 或案號取得詳細。
    /// </summary>
    Task<Result<IssueReportDetailDto>> GetDetailAsync(
        Guid? id,
        string? reportNumber,
        CancellationToken cancellationToken = default);
}
