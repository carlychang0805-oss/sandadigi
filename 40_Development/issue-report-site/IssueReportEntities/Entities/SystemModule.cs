using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueReportEntities.Entities;

/// <summary>
/// 系統模組主檔（system_module）。
/// </summary>
[Table("system_module")]
public class SystemModule
{
    /// <summary>
    /// 模組 ID（主鍵）。
    /// </summary>
    [Key]
    [Column("module_id")]
    public Guid ModuleId { get; set; }

    /// <summary>
    /// 模組名稱。
    /// </summary>
    [Column("module_name")]
    [StringLength(100)]
    public string ModuleName { get; set; } = string.Empty;

    /// <summary>
    /// 系統模組代碼。
    /// </summary>
    [Column("system_module_code")]
    [StringLength(50)]
    public string SystemModuleCode { get; set; } = string.Empty;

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
