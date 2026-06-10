using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueReportEntities.Entities;

/// <summary>
/// 每日案號序號（sys_issuereport_dailyseq）。
/// </summary>
[Table("sys_issuereport_dailyseq")]
public class SysIssuereportDailyseq
{
    /// <summary>
    /// 回報日期（主鍵）。
    /// </summary>
    [Key]
    [Column("report_date")]
    public DateOnly ReportDate { get; set; }

    /// <summary>
    /// 當日最後序號。
    /// </summary>
    [Column("last_number")]
    public int LastNumber { get; set; }

    /// <summary>
    /// 建立時間。
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 建立者 ID。
    /// </summary>
    [Column("created_by")]
    public Guid CreatedBy { get; set; }

    /// <summary>
    /// 最後更新時間。
    /// </summary>
    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 最後更新者 ID。
    /// </summary>
    [Column("updated_by")]
    public Guid? UpdatedBy { get; set; }

    /// <summary>
    /// 軟刪除標記。
    /// </summary>
    [Column("is_invalid")]
    public bool IsInvalid { get; set; }
}
