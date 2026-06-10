using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueReportEntities.Entities;

/// <summary>
/// 問題狀態主檔（sys_issuereport_status）。
/// </summary>
[Table("sys_issuereport_status")]
public class SysIssuereportStatus
{
    /// <summary>
    /// 狀態代碼（主鍵）。
    /// </summary>
    [Key]
    [Column("status_code")]
    [StringLength(20)]
    public string StatusCode { get; set; } = string.Empty;

    /// <summary>
    /// 狀態顯示名稱。
    /// </summary>
    [Column("status_name")]
    [StringLength(50)]
    public string StatusName { get; set; } = string.Empty;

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

    /// <summary>
    /// 關聯回報主檔。
    /// </summary>
    public virtual ICollection<SysIssuereport> Issuereports { get; set; } = [];
}
