using IssueReportSite.Models;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 系統模組查詢服務介面。
/// </summary>
public interface ISystemModuleLookupService
{
    /// <summary>
    /// 取得有效系統模組下拉選項。
    /// </summary>
    Task<Result<IReadOnlyList<SystemModuleOptionDto>>> GetActiveModulesAsync(
        CancellationToken cancellationToken = default);
}
