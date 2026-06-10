// <spec-ref>F-001-問題回報前台</spec-ref>
// <last-sync>2026-06-10

using IssueReportEntities;
using IssueReportEntities.Entities;
using IssueReportSite.Enums;
using IssueReportSite.Helpers;
using IssueReportSite.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 問題回報建立服務。
/// </summary>
public class IssueReportCreateService(
    IssueReportDbContext context,
    ILogger<IssueReportCreateService> logger) : IIssueReportCreateService
{
    /// <inheritdoc />
    public async Task<Result<(Guid Id, string ReportNumber)>> CreateAsync(
        string reporterName,
        string systemModuleCode,
        string issueDescription,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        var trimmedName = reporterName.Trim();
        var trimmedDescription = issueDescription.Trim();
        var trimmedModuleCode = systemModuleCode.Trim();

        if (string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length > 100)
        {
            return Result<(Guid, string)>.Failure("姓名為必填且不可超過 100 字", "IR-CREATE-VALIDATION-001");
        }

        if (string.IsNullOrWhiteSpace(trimmedDescription) || trimmedDescription.Length > 4000)
        {
            return Result<(Guid, string)>.Failure("問題描述為必填且不可超過 4000 字", "IR-CREATE-VALIDATION-002");
        }

        var moduleExists = await context.SystemModules
            .AsNoTracking()
            .AnyAsync(m => !m.IsInvalid && m.SystemModuleCode == trimmedModuleCode, cancellationToken);

        if (!moduleExists)
        {
            return Result<(Guid, string)>.Failure("請選擇有效的系統", "IR-CREATE-VALIDATION-003");
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var now = DateTimeHelper.GetCurrentTime();
            var today = DateTimeHelper.GetCurrentDate();
            var reportNumber = await AllocateReportNumberAsync(today, actorUserId, now, cancellationToken);

            var entity = new SysIssuereport
            {
                ReportNumber = reportNumber,
                SystemModuleCode = trimmedModuleCode,
                ReporterName = trimmedName,
                IssueDescription = trimmedDescription,
                StatusCode = IssueReportStatusCode.Backlog.ToPersistedCode(),
                ReportAt = now,
                CreatedAt = now,
                CreatedBy = actorUserId,
                IsInvalid = false
            };

            context.SysIssuereports.Add(entity);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<(Guid, string)>.Success((entity.Id, reportNumber), reportNumber);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "建立問題回報失敗");
            return Result<(Guid, string)>.Failure("建立問題回報失敗，請稍後再試", "IR-CREATE-001");
        }
    }

    private async Task<string> AllocateReportNumberAsync(
        DateOnly reportDate,
        Guid actorUserId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var dailySeq = await context.SysIssuereportDailyseqs
            .FirstOrDefaultAsync(d => d.ReportDate == reportDate && !d.IsInvalid, cancellationToken);

        int nextNumber;
        if (dailySeq is null)
        {
            nextNumber = 1;
            context.SysIssuereportDailyseqs.Add(new SysIssuereportDailyseq
            {
                ReportDate = reportDate,
                LastNumber = nextNumber,
                CreatedAt = now,
                CreatedBy = actorUserId,
                IsInvalid = false
            });
        }
        else
        {
            nextNumber = dailySeq.LastNumber + 1;
            dailySeq.LastNumber = nextNumber;
            dailySeq.UpdatedAt = now;
            dailySeq.UpdatedBy = actorUserId;
        }

        return $"IR-{reportDate:yyyyMMdd}-{nextNumber:D3}";
    }
}
