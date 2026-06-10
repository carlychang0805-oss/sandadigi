using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueReportEntities.Entities;

/// <summary>
/// 處理回覆歷程（sys_issuereport_feedback）。
/// </summary>
[Table("sys_issuereport_feedback")]
public class SysIssuereportFeedback
{
    /// <summary>
    /// 主鍵。
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    /// <summary>
    /// 所屬回報主檔 ID。
    /// </summary>
    [Column("issuereport_id")]
    public Guid IssuereportId { get; set; }

    /// <summary>
    /// 案件內序號（由 DB trigger 指派；INSERT 時保持 null 勿寫 0）。
    /// </summary>
    [Column("seq")]
    public int? Seq { get; set; }

    /// <summary>
    /// 提交前狀態。
    /// </summary>
    [Column("from_status_code")]
    [StringLength(20)]
    public string? FromStatusCode { get; set; }

    /// <summary>
    /// 提交後狀態。
    /// </summary>
    [Column("to_status_code")]
    [StringLength(20)]
    public string ToStatusCode { get; set; } = string.Empty;

    /// <summary>
    /// 本次處理回覆。
    /// </summary>
    [Column("feedback_text")]
    public string? FeedbackText { get; set; }

    /// <summary>
    /// 本次提交時間。
    /// </summary>
    [Column("feedback_at")]
    public DateTime FeedbackAt { get; set; }

    /// <summary>
    /// 資料列建立時間。
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 建立者 ID。
    /// </summary>
    [Column("created_by")]
    public Guid CreatedBy { get; set; }

    /// <summary>
    /// 回覆／處理人員 ID（OAuth 後解析顯示名）。
    /// </summary>
    [Column("feedback_by")]
    public Guid FeedbackBy { get; set; }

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
    /// 回報主檔導覽。
    /// </summary>
    public virtual SysIssuereport? Issuereport { get; set; }
}
