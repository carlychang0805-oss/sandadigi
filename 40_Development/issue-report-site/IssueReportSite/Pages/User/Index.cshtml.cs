// <spec-ref>F-001-問題回報前台</spec-ref>
// <last-sync>2026-06-10

using System.ComponentModel.DataAnnotations;
using IssueReportSite.Constants;
using IssueReportSite.Helpers;
using IssueReportSite.Services.IssueReport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IssueReportSite.Pages.User;

/// <summary>
/// 問題回報提交頁 PageModel。
/// </summary>
public class IndexModel(
    ISystemModuleLookupService moduleLookup,
    IIssueReportCreateService createService,
    ILogger<IndexModel> logger) : IssueReportPageModelBase
{
    /// <summary>
    /// 表單輸入。
    /// </summary>
    [BindProperty]
    public CreateReportInput Input { get; set; } = new();

    /// <summary>
    /// 系統模組下拉選項。
    /// </summary>
    public SelectList SystemModuleOptions { get; private set; } = new(Enumerable.Empty<object>(), "Code", "Name");

    /// <summary>
    /// 顯示用提交時間。
    /// </summary>
    public string DisplayCreatedAt { get; private set; } = string.Empty;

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
        await LoadPageAsync();
    }

    /// <summary>
    /// 提交回報。
    /// </summary>
    /// <returns>頁面或重新導向結果。</returns>
    public async Task<IActionResult> OnPostCreateAsync()
    {
        await LoadPageAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var result = await createService.CreateAsync(
                Input.ReporterName,
                Input.SystemModuleCode,
                Input.IssueDescription,
                SystemActor.Id);

            if (!result.IsSuccess || result.Data == default)
            {
                SetErrorMessage(result.Message ?? "提交失敗");
                return Page();
            }

            SuccessMessage = $"提交成功，案號：{result.Data.ReportNumber}";
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "提交問題回報失敗");
            SetErrorMessage("提交失敗，請稍後再試");
            return Page();
        }
    }

    private async Task LoadPageAsync()
    {
        DisplayCreatedAt = DateTimeHelper.FormatDateTime(DateTimeHelper.GetCurrentTime());

        var modulesResult = await moduleLookup.GetActiveModulesAsync();
        if (modulesResult.IsSuccess && modulesResult.Data is not null)
        {
            SystemModuleOptions = new SelectList(modulesResult.Data, "Code", "Name");
        }
    }

    /// <summary>
    /// 提交表單輸入模型。
    /// </summary>
    public class CreateReportInput
    {
        /// <summary>
        /// 回報人姓名。
        /// </summary>
        [Required(ErrorMessage = "請輸入姓名")]
        [Display(Name = "姓名")]
        [StringLength(100, ErrorMessage = "姓名不可超過 100 字")]
        public string ReporterName { get; set; } = string.Empty;

        /// <summary>
        /// 系統模組代碼。
        /// </summary>
        [Required(ErrorMessage = "請選擇系統")]
        [Display(Name = "系統")]
        public string SystemModuleCode { get; set; } = string.Empty;

        /// <summary>
        /// 問題描述。
        /// </summary>
        [Required(ErrorMessage = "請輸入回報問題")]
        [Display(Name = "回報問題")]
        [StringLength(4000, ErrorMessage = "問題描述不可超過 4000 字")]
        public string IssueDescription { get; set; } = string.Empty;
    }
}
