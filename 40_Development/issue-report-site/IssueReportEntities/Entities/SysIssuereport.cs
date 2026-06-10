using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueReportEntities.Entities;

/// <summary>
/// 問題回報主檔（sys_issuereport）。
/// </summary>
[Table("sys_issuereport")]
public class SysIssuereport
{
    /// <summary>
    /// 主鍵。
    /// </summary>
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    /// <summary>
    /// 案號（IR-YYYYMMDD-NNN）。
    /// </summary>
    [Column("report_number")]
    [StringLength(32)]
    public string? ReportNumber { get; set; }

    /// <summary>
    /// 受影響系統代碼。
    /// </summary>
    [Column("system_module_code")]
    [StringLength(50)]
    public string SystemModuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 回報人姓名。
    /// </summary>
    [Column("reporter_name")]
    [StringLength(100)]
    public string ReporterName { get; set; } = string.Empty;

    /// <summary>
    /// 問題描述。
    /// </summary>
    [Column("issue_description")]
    public string IssueDescription { get; set; } = string.Empty;

    /// <summary>
    /// 狀態代碼。
    /// </summary>
    [Column("status_code")]
    [StringLength(20)]
    public string StatusCode { get; set; } = string.Empty;

    /// <summary>
    /// 回報提交時間（業務事件）。
    /// </summary>
    [Column("report_at")]
    public DateTime ReportAt { get; set; }

    /// <summary>
    /// 資料列建立時間。
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 最新一筆處理回覆投影。
    /// </summary>
    [Column("issue_feedback")]
    public string? IssueFeedback { get; set; }

    /// <summary>
    /// 最新回覆時間。
    /// </summary>
    [Column("feedback_at")]
    public DateTime? FeedbackAt { get; set; }

    /// <summary>
    /// 使用者確認時間。
    /// </summary>
    [Column("user_confirmation_at")]
    public DateTime? UserConfirmationAt { get; set; }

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
    /// 狀態導覽。
    /// </summary>
    public virtual SysIssuereportStatus? Status { get; set; }

    /// <summary>
    /// 系統模組導覽。
    /// </summary>
    public virtual SystemModule? SystemModule { get; set; }

    /// <summary>
    /// 回覆歷程。
    /// </summary>
    public virtual ICollection<SysIssuereportFeedback> Feedbacks { get; set; } = [];
}
