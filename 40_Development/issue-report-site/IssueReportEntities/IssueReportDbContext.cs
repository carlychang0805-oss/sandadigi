using IssueReportEntities.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueReportEntities;

/// <summary>
/// IssueReport 資料庫上下文（Phase 1：public schema）。
/// </summary>
public class IssueReportDbContext : DbContext
{
    /// <summary>
    /// 初始化 DbContext。
    /// </summary>
    /// <param name="options">DbContext 選項。</param>
    public IssueReportDbContext(DbContextOptions<IssueReportDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// 問題回報主檔。
    /// </summary>
    public DbSet<SysIssuereport> SysIssuereports { get; set; } = null!;

    /// <summary>
    /// 處理回覆歷程。
    /// </summary>
    public DbSet<SysIssuereportFeedback> SysIssuereportFeedbacks { get; set; } = null!;

    /// <summary>
    /// 問題狀態主檔。
    /// </summary>
    public DbSet<SysIssuereportStatus> SysIssuereportStatuses { get; set; } = null!;

    /// <summary>
    /// 每日案號序號。
    /// </summary>
    public DbSet<SysIssuereportDailyseq> SysIssuereportDailyseqs { get; set; } = null!;

    /// <summary>
    /// 系統模組主檔。
    /// </summary>
    public DbSet<SystemModule> SystemModules { get; set; } = null!;

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<SysIssuereport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_sys_issuereport");
            entity.HasIndex(e => e.ReportNumber, "uq_sys_issuereport_report_number").IsUnique();
            entity.HasIndex(e => e.ReportAt, "idx_sys_issuereport_report_at").IsDescending();
            entity.HasIndex(e => e.CreatedAt, "idx_sys_issuereport_created_at").IsDescending();
            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.ReportAt).HasDefaultValueSql("now()");
            entity.HasOne(e => e.Status)
                .WithMany(s => s.Issuereports)
                .HasForeignKey(e => e.StatusCode)
                .HasConstraintName("fk_sys_issuereport_status");
            entity.HasOne(e => e.SystemModule)
                .WithMany(m => m.Issuereports)
                .HasPrincipalKey(m => m.SystemModuleCode)
                .HasForeignKey(e => e.SystemModuleCode)
                .HasConstraintName("fk_sys_issuereport_system_module");
        });

        modelBuilder.Entity<SysIssuereportFeedback>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_sys_issuereport_feedback");
            entity.HasIndex(e => new { e.IssuereportId, e.Seq }, "uq_sys_issuereport_feedback_report_seq").IsUnique();
            entity.Property(e => e.Seq).IsRequired(false);
            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FeedbackAt).HasDefaultValueSql("now()");
            entity.HasOne(e => e.Issuereport)
                .WithMany(r => r.Feedbacks)
                .HasForeignKey(e => e.IssuereportId)
                .HasConstraintName("fk_sys_issuereport_feedback_report");
        });

        modelBuilder.Entity<SysIssuereportStatus>(entity =>
        {
            entity.HasKey(e => e.StatusCode).HasName("pk_sys_issuereport_status");
            entity.HasIndex(e => e.StatusName, "uq_sys_issuereport_status_name").IsUnique();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<SysIssuereportDailyseq>(entity =>
        {
            entity.HasKey(e => e.ReportDate).HasName("pk_sys_issuereport_dailyseq");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<SystemModule>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("pk_system_module");
            entity.HasIndex(e => e.ModuleName, "uq_system_module_module_name").IsUnique();
            entity.HasIndex(e => e.SystemModuleCode, "uq_system_module_system_module_code").IsUnique();
            entity.Property(e => e.ModuleId).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
        });
    }
}
