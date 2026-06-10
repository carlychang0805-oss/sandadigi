// <spec-ref>F-001-問題回報前台</spec-ref>
// <last-sync>2026-06-10

using IssueReportSite.Constants;
using IssueReportSite.Services.IssueReport;
using Microsoft.AspNetCore.Mvc;

namespace IssueReportSite.Pages.User;

/// <summary>
/// 問題回報詳細頁 PageModel。
/// </summary>
public class DetailsModel(
    IIssueReportStatusQueryService queryService,
    IIssueReportUserConfirmService confirmService,
    ILogger<DetailsModel> logger) : IssueReportPageModelBase
{
    /// <summary>
    /// 回報主檔 ID。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public Guid? Id { get; set; }

    /// <summary>
    /// 案號。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public string? ReportNumber { get; set; }

    /// <summary>
    /// 詳細資料。
    /// </summary>
    public IssueReportDetailDto? Detail { get; private set; }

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
    public async Task<IActionResult> OnGetAsync()
    {
        var result = await queryService.GetDetailAsync(Id, ReportNumber);
        if (!result.IsSuccess || result.Data is null)
        {
            SetErrorMessage(result.Message ?? "找不到回報資料");
            return RedirectToPage("/User/Status");
        }

        Detail = result.Data;
        return Page();
    }

    /// <summary>
    /// 確認已修復。
    /// </summary>
    public async Task<IActionResult> OnPostConfirmFixedAsync()
    {
        return await ConfirmAsync(confirmService.ConfirmFixedAsync);
    }

    /// <summary>
    /// 確認尚未修復。
    /// </summary>
    public async Task<IActionResult> OnPostConfirmNotFixedAsync()
    {
        return await ConfirmAsync(confirmService.ConfirmNotFixedAsync);
    }

    private async Task<IActionResult> ConfirmAsync(
        Func<Guid, Guid, string?, CancellationToken, Task<Models.Result>> confirmAction)
    {
        if (!Id.HasValue)
        {
            SetErrorMessage("缺少必要參數");
            return RedirectToPage("/User/Status");
        }

        try
        {
            var result = await confirmAction(Id.Value, SystemActor.Id, ConfirmFeedback, CancellationToken.None);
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
            logger.LogError(ex, "詳細頁使用者確認失敗 Id={Id}", Id);
            SetErrorMessage("確認失敗，請稍後再試");
        }

        return RedirectToPage(new { Id, ReportNumber });
    }
}
