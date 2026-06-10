using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IssueReportSite.Pages;

/// <summary>
/// IssueReport 站台 PageModel 基底（Phase 4 前）。
/// </summary>
public abstract class IssueReportPageModelBase : PageModel
{
    /// <summary>
    /// 設定成功訊息至 TempData。
    /// </summary>
    /// <param name="message">訊息內容。</param>
    protected void SetSuccessMessage(string message) => TempData["SuccessMessage"] = message;

    /// <summary>
    /// 設定錯誤訊息至 TempData。
    /// </summary>
    /// <param name="message">訊息內容。</param>
    protected void SetErrorMessage(string message) => TempData["ErrorMessage"] = message;
}
