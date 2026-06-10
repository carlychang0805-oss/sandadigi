using System.Globalization;

namespace IssueReportSite.Helpers;

/// <summary>
/// 時間輔助；persisted 欄位以 UTC 寫入，顯示時轉為本機時間。
/// </summary>
public static class DateTimeHelper
{
    private const string DefaultFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    /// 取得目前 UTC 時間（persisted 欄位寫入用）。
    /// </summary>
    /// <returns>UTC 時間。</returns>
    public static DateTime GetCurrentTime() => DateTime.UtcNow;

    /// <summary>
    /// 取得目前 UTC 日期。
    /// </summary>
    /// <returns>UTC 日期。</returns>
    public static DateOnly GetCurrentDate() => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>
    /// 格式化 persisted 時間戳記（以 UTC 語意解讀後轉本機時間顯示）。
    /// </summary>
    /// <param name="value">時間值。</param>
    /// <param name="format">格式字串。</param>
    /// <returns>格式化字串；null 時回傳「—」。</returns>
    public static string FormatDateTime(DateTime? value, string format = DefaultFormat)
    {
        if (!value.HasValue)
        {
            return "—";
        }

        return FormatDateTime(value.Value, format);
    }

    /// <summary>
    /// 格式化 persisted 時間戳記（以 UTC 語意解讀後轉本機時間顯示）。
    /// </summary>
    /// <param name="value">時間值。</param>
    /// <param name="format">格式字串。</param>
    /// <returns>格式化字串。</returns>
    public static string FormatDateTime(DateTime value, string format = DefaultFormat)
    {
        return NormalizeToUtc(value).ToLocalTime().ToString(format, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 將 persisted 時間正規化為 UTC 語意。
    /// </summary>
    /// <param name="value">時間值。</param>
    /// <returns>UTC 時間。</returns>
    private static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value.ToUniversalTime()
        };
}
