// <spec-ref>F-001-問題回報前台</spec-ref>
// <last-sync>2026-06-10

using IssueReportSite.Constants;
using IssueReportSite.Enums;
using IssueReportSite.Helpers;
using IssueReportSite.Models;
using IssueReportSite.Services.IssueReport;
using Microsoft.AspNetCore.Mvc;

namespace IssueReportSite.Pages.User;

/// <summary>
/// 狀態查詢頁 PageModel。
/// </summary>
public class StatusModel(
    IIssueReportStatusQueryService queryService,
    IIssueReportUserConfirmService confirmService,
    ILogger<StatusModel> logger) : IssueReportPageModelBase
{
    private const int PageSize = 10;

    /// <summary>
    /// 案號查詢條件。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public string? ReportNumber { get; set; }

    /// <summary>
    /// 分頁頁碼。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 查詢結果卡。
    /// </summary>
    public IssueReportQueryResultDto? QueryResult { get; private set; }

    /// <summary>
    /// 是否顯示查無提示。
    /// </summary>
    public bool ShowNotFound { get; private set; }

    /// <summary>
    /// 分頁清單。
    /// </summary>
    public PaginatedList<IssueReportListRowDto>? IssueList { get; private set; }

    /// <summary>
    /// 成功訊息。
    /// </summary>
    [TempData]
    public string? SuccessMessage { get; set; }

    /// <summary>
    /// 使用者確認說明（選填）。
    /// </summary>
    [BindProperty]
    public string? ConfirmFeedback { get; set; }

    /// <summary>
    /// 頁面載入。
    /// </summary>
    public async Task OnGetAsync()
    {
        await LoadListAsync();

        if (!string.IsNullOrWhiteSpace(ReportNumber))
        {
            var result = await queryService.GetByReportNumberAsync(ReportNumber);
            if (result.IsSuccess)
            {
                QueryResult = result.Data;
            }
            else
            {
                ShowNotFound = true;
            }
        }
    }

    /// <summary>
    /// 確認已修復。
    /// </summary>
    /// <param name="id">回報主檔 ID。</param>
    public async Task<IActionResult> OnPostConfirmFixedAsync(Guid id)
    {
        return await ConfirmAsync(id, confirmService.ConfirmFixedAsync);
    }

    /// <summary>
    /// 確認尚未修復。
    /// </summary>
    /// <param name="id">回報主檔 ID。</param>
    public async Task<IActionResult> OnPostConfirmNotFixedAsync(Guid id)
    {
        return await ConfirmAsync(id, confirmService.ConfirmNotFixedAsync);
    }

    private async Task<IActionResult> ConfirmAsync(
        Guid id,
        Func<Guid, Guid, string?, CancellationToken, Task<Result>> confirmAction)
    {
        try
        {
            var result = await confirmAction(id, SystemActor.Id, ConfirmFeedback, CancellationToken.None);
            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message ?? "確認成功");
            }
            else
            {
                SetErrorMessage(result.Message ?? "確認失敗");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "使用者確認失敗 Id={Id}", id);
            SetErrorMessage("確認失敗，請稍後再試");
        }

        return RedirectToPage(new { ReportNumber, PageIndex });
    }

    private async Task LoadListAsync()
    {
        var listResult = await queryService.GetPagedListAsync(PageIndex, PageSize);
        if (listResult.IsSuccess)
        {
            IssueList = listResult.Data;
        }
    }
}
