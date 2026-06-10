namespace IssueReportSite.Models;

/// <summary>
/// 分頁清單模型（對齊 EIPLib.Models.PaginatedList；EIPLib 可用時改引用）。
/// </summary>
/// <typeparam name="T">項目型別。</typeparam>
public class PaginatedList<T>
{
    /// <summary>
    /// 初始化分頁清單。
    /// </summary>
    /// <param name="items">當頁項目。</param>
    /// <param name="count">總筆數。</param>
    /// <param name="pageIndex">頁碼（從 1 開始）。</param>
    /// <param name="pageSize">每頁筆數。</param>
    public PaginatedList(IReadOnlyList<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        TotalPages = pageSize > 0 ? (int)Math.Ceiling(count / (double)pageSize) : 0;
        PageSize = pageSize;
        TotalItems = count;
        Items = items;
    }

    /// <summary>
    /// 當頁項目。
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// 頁碼（從 1 開始）。
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// 總頁數。
    /// </summary>
    public int TotalPages { get; }

    /// <summary>
    /// 每頁筆數。
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// 總筆數。
    /// </summary>
    public int TotalItems { get; }

    /// <summary>
    /// 是否有上一頁。
    /// </summary>
    public bool HasPreviousPage => PageIndex > 1;

    /// <summary>
    /// 是否有下一頁。
    /// </summary>
    public bool HasNextPage => PageIndex < TotalPages;
}
