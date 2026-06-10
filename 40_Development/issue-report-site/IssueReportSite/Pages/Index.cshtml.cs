using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IssueReportSite.Pages;

/// <summary>
/// 根路徑導向 User/Index。
/// </summary>
public class IndexModel : PageModel
{
    /// <summary>
    /// 重新導向至問題回報前台。
    /// </summary>
    public IActionResult OnGet() => RedirectToPage("/User/Index");
}
