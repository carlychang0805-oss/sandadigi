// <spec-ref>F-001-問題回報前台</spec-ref>
// <last-sync>2026-06-10

using IssueReportEntities;
using IssueReportEntities.Entities;
using IssueReportSite.Helpers;
using IssueReportSite.Models;
using IssueReportSite.Services.IssueReport;
using Microsoft.EntityFrameworkCore;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 問題回報查詢服務。
/// </summary>
public class IssueReportStatusQueryService(
    IssueReportDbContext context,
    ILogger<IssueReportStatusQueryService> logger) : IIssueReportStatusQueryService
{
    /// <inheritdoc />
    public async Task<Result<IssueReportQueryResultDto>> GetByReportNumberAsync(
        string reportNumber,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var trimmed = reportNumber.Trim();
            var entity = await BuildBaseQuery()
                .FirstOrDefaultAsync(r => r.ReportNumber == trimmed, cancellationToken);

            if (entity is null)
            {
                return Result<IssueReportQueryResultDto>.NotFound("查無此案號");
            }

            return Result<IssueReportQueryResultDto>.Success(MapQueryResult(entity));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "案號查詢失敗 ReportNumber={ReportNumber}", reportNumber);
            return Result<IssueReportQueryResultDto>.Failure("查詢失敗，請稍後再試", "IR-QUERY-001");
        }
    }

    /// <inheritdoc />
    public async Task<Result<PaginatedList<IssueReportListRowDto>>> GetPagedListAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            pageSize = pageSize < 1 ? 10 : pageSize;

            var query = BuildBaseQuery().OrderByDescending(r => r.ReportNumber);
            var count = await query.CountAsync(cancellationToken);
            var rows = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new IssueReportListRowDto
                {
                    Id = r.Id,
                    ReportNumber = r.ReportNumber ?? string.Empty,
                    ReporterName = r.ReporterName,
                    StatusCode = r.StatusCode,
                    StatusName = r.Status!.StatusName,
                    ReportAt = r.ReportAt
                })
                .ToListAsync(cancellationToken);

            var items = rows
                .Select(MapUserFacingListRow)
                .ToList();

            return Result<PaginatedList<IssueReportListRowDto>>.Success(
                new PaginatedList<IssueReportListRowDto>(items, count, pageIndex, pageSize));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入清單失敗");
            return Result<PaginatedList<IssueReportListRowDto>>.Failure("載入清單失敗，請稍後再試", "IR-QUERY-002");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IssueReportDetailDto>> GetDetailAsync(
        Guid? id,
        string? reportNumber,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = BuildBaseQuery();
            SysIssuereport? entity;
            if (id.HasValue)
            {
                entity = await context.SysIssuereports
                    .AsNoTracking()
                    .Where(r => r.Id == id.Value && !r.IsInvalid)
                    .Include(r => r.Status)
                    .Include(r => r.SystemModule)
                    .Include(r => r.Feedbacks.Where(f => !f.IsInvalid))
                    .FirstOrDefaultAsync(cancellationToken);
            }
            else
            {
                entity = await context.SysIssuereports
                    .AsNoTracking()
                    .Where(r => r.ReportNumber == (reportNumber ?? string.Empty).Trim() && !r.IsInvalid)
                    .Include(r => r.Status)
                    .Include(r => r.SystemModule)
                    .Include(r => r.Feedbacks.Where(f => !f.IsInvalid))
                    .FirstOrDefaultAsync(cancellationToken);
            }

            if (entity is null)
            {
                return Result<IssueReportDetailDto>.NotFound("找不到回報資料");
            }

            var statusNames = await context.SysIssuereportStatuses
                .AsNoTracking()
                .Where(s => !s.IsInvalid)
                .ToDictionaryAsync(s => s.StatusCode, s => s.StatusName, cancellationToken);

            var history = entity.Feedbacks
                .OrderBy(f => f.Seq ?? int.MaxValue)
                .Select(f => new FeedbackHistoryRowDto
                {
                    Seq = f.Seq ?? 0,
                    FromStatusName = f.FromStatusCode is null
                        ? null
                        : IssueReportStatusUiHelper.GetUserFacingStatusName(
                            f.FromStatusCode,
                            statusNames.GetValueOrDefault(f.FromStatusCode)),
                    ToStatusName = IssueReportStatusUiHelper.GetUserFacingStatusName(
                        f.ToStatusCode,
                        statusNames.GetValueOrDefault(f.ToStatusCode, f.ToStatusCode)),
                    FeedbackText = f.FeedbackText,
                    FeedbackAt = f.FeedbackAt,
                    HandlerName = IssueReportFeedbackDisplayHelper.GetHandlerDisplayName(f.FeedbackBy)
                })
                .ToList();

            return Result<IssueReportDetailDto>.Success(new IssueReportDetailDto
            {
                Id = entity.Id,
                ReportNumber = entity.ReportNumber ?? string.Empty,
                StatusCode = entity.StatusCode,
                StatusName = IssueReportStatusUiHelper.GetUserFacingStatusName(
                    entity.StatusCode,
                    entity.Status!.StatusName),
                ReporterName = entity.ReporterName,
                SystemModuleName = entity.SystemModule!.ModuleName,
                IssueDescription = entity.IssueDescription,
                IssueFeedback = entity.IssueFeedback,
                ReportAt = entity.ReportAt,
                CreatedAt = entity.CreatedAt,
                UserConfirmationAt = entity.UserConfirmationAt,
                FeedbackHistory = history
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入詳細失敗 Id={Id} ReportNumber={ReportNumber}", id, reportNumber);
            return Result<IssueReportDetailDto>.Failure("載入詳細失敗，請稍後再試", "IR-QUERY-003");
        }
    }

    private IQueryable<SysIssuereport> BuildBaseQuery()
    {
        return context.SysIssuereports
            .AsNoTracking()
            .Where(r => !r.IsInvalid)
            .Include(r => r.Status)
            .Include(r => r.SystemModule);
    }

    private static IssueReportQueryResultDto MapQueryResult(SysIssuereport entity) => new()
    {
        Id = entity.Id,
        ReportNumber = entity.ReportNumber ?? string.Empty,
        StatusCode = entity.StatusCode,
        StatusName = IssueReportStatusUiHelper.GetUserFacingStatusName(
            entity.StatusCode,
            entity.Status!.StatusName),
        ReporterName = entity.ReporterName,
        IssueDescription = entity.IssueDescription,
        IssueFeedback = entity.IssueFeedback,
        ReportAt = entity.ReportAt
    };

    private static IssueReportListRowDto MapUserFacingListRow(IssueReportListRowDto row) => new()
    {
        Id = row.Id,
        ReportNumber = row.ReportNumber,
        ReporterName = row.ReporterName,
        StatusCode = row.StatusCode,
        StatusName = IssueReportStatusUiHelper.GetUserFacingStatusName(row.StatusCode, row.StatusName),
        ReportAt = row.ReportAt
    };
}
