using IssueReportSite.Models;

namespace IssueReportSite.Services.Admin;

/// <summary>
/// 後台問題回報查詢服務介面。
/// </summary>
public interface IAdminIssueReportQueryService
{
    /// <summary>
    /// 取得篩選下拉選項。
    /// </summary>
    Task<Result<AdminIssueReportFilterOptionsDto>> GetFilterOptionsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 篩選 + 分頁清單。
    /// </summary>
    Task<Result<PaginatedList<AdminIssueReportListRowDto>>> QueryPagedAsync(
        AdminIssueReportFilter filter,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 載入 Admin/Edit 合併頁資料。
    /// </summary>
    Task<Result<AdminEditIssueReportDto>> GetForEditAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
