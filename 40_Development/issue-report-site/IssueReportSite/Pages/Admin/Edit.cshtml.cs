// <spec-ref>F-003-問題處理流程</spec-ref>
// <last-sync>2026-06-10

using System.ComponentModel.DataAnnotations;
using IssueReportSite.Constants;
using IssueReportSite.Enums;
using IssueReportSite.Services.Admin;
using Microsoft.AspNetCore.Mvc;

namespace IssueReportSite.Pages.Admin;

/// <summary>
/// 後台合併處理頁 PageModel。
/// </summary>
public class EditModel(
    IAdminIssueReportQueryService queryService,
    IUpdateFeedbackService updateFeedbackService,
    ILogger<EditModel> logger) : IssueReportPageModelBase
{
    /// <summary>
    /// 回報主檔 ID。
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    /// <summary>
    /// 載入資料。
    /// </summary>
    public AdminEditIssueReportDto? EditData { get; private set; }

    /// <summary>
    /// 提交表單。
    /// </summary>
    [BindProperty]
    public EditSubmitInput Input { get; set; } = new();

    /// <summary>
    /// 成功訊息。
    /// </summary>
    [TempData]
    public string? SuccessMessage { get; set; }

    /// <summary>
    /// 頁面載入。
    /// </summary>
    public async Task<IActionResult> OnGetAsync()
    {
        var result = await queryService.GetForEditAsync(Id);
        if (!result.IsSuccess || result.Data is null)
        {
            SetErrorMessage(result.Message ?? "找不到回報資料");
            return RedirectToPage("/Admin/Index");
        }

        EditData = result.Data;
        Input.TargetStatusCode = result.Data.StatusCode;
        return Page();
    }

    /// <summary>
    /// 維運提交。
    /// </summary>
    public async Task<IActionResult> OnPostSubmitAsync()
    {
        try
        {
            var request = new AdminEditSubmitRequest
            {
                Id = Id,
                TargetStatusCode = Input.TargetStatusCode,
                FeedbackText = Input.FeedbackText
            };

            var result = await updateFeedbackService.SubmitAsync(request, SystemActor.Id);
            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message ?? "提交失敗");
                return await ReloadPageAsync();
            }

            SetSuccessMessage(result.Message ?? "提交成功");
            return RedirectToPage(new { Id });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Admin Edit 提交失敗 Id={Id}", Id);
            SetErrorMessage("提交失敗，請稍後再試");
            return await ReloadPageAsync();
        }
    }

    private async Task<IActionResult> ReloadPageAsync()
    {
        var result = await queryService.GetForEditAsync(Id);
        EditData = result.Data;
        return Page();
    }

    public class EditSubmitInput
    {
        /// <summary>
        /// 目標狀態代碼。
        /// </summary>
        [Required(ErrorMessage = "請選擇目標狀態")]
        public string TargetStatusCode { get; set; } = string.Empty;

        /// <summary>
        /// 本次處理回覆。
        /// </summary>
        [StringLength(2000, ErrorMessage = "處理回覆不可超過 2000 字")]
        public string? FeedbackText { get; set; }
    }
}
