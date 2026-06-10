// <spec-ref>F-002-問題管理後台</spec-ref>
// <last-sync>2026-06-10

using IssueReportSite.Models;
using IssueReportSite.Services.Admin;
using Microsoft.AspNetCore.Mvc;

namespace IssueReportSite.Pages.Admin;

/// <summary>
/// 後台清單頁 PageModel。
/// </summary>
public class IndexModel(
    IAdminIssueReportQueryService queryService,
    ILogger<IndexModel> logger) : IssueReportPageModelBase
{
    private const int PageSize = 10;

    /// <summary>
    /// 分頁清單。
    /// </summary>
    public PaginatedList<AdminIssueReportListRowDto>? IssueReports { get; private set; }

    /// <summary>
    /// 篩選下拉選項。
    /// </summary>
    public AdminIssueReportFilterOptionsDto FilterOptions { get; private set; } = new();

    /// <summary>
    /// 分頁頁碼。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 系統模組篩選。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public string? FilterSystemModuleCode { get; set; }

    /// <summary>
    /// 回報人篩選。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public string? FilterReporterName { get; set; }

    /// <summary>
    /// 狀態篩選。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public string? FilterStatusCode { get; set; }

    /// <summary>
    /// 成功訊息。
    /// </summary>
    [TempData]
    public string? SuccessMessage { get; set; }

    /// <summary>
    /// 頁面載入。
    /// </summary>
    public async Task OnGetAsync()
    {
        try
        {
            var optionsResult = await queryService.GetFilterOptionsAsync();
            if (optionsResult.IsSuccess && optionsResult.Data is not null)
            {
                FilterOptions = optionsResult.Data;
            }

            var filter = BuildFilter();
            var listResult = await queryService.QueryPagedAsync(filter, PageIndex, PageSize);
            if (listResult.IsSuccess)
            {
                IssueReports = listResult.Data;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入後台清單失敗");
            SetErrorMessage("載入清單失敗，請稍後再試");
        }
    }

    private AdminIssueReportFilter BuildFilter() => new()
    {
        SystemModuleCode = FilterSystemModuleCode,
        ReporterName = FilterReporterName,
        StatusCode = FilterStatusCode
    };
}
