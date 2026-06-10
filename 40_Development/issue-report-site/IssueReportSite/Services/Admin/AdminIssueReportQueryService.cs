// <spec-ref>F-002-問題管理後台</spec-ref>
// <last-sync>2026-06-10

using IssueReportEntities;
using IssueReportEntities.Entities;
using IssueReportSite.Enums;
using IssueReportSite.Helpers;
using IssueReportSite.Models;
using IssueReportSite.Services.IssueReport;
using Microsoft.EntityFrameworkCore;

namespace IssueReportSite.Services.Admin;

/// <summary>
/// 後台問題回報查詢服務。
/// </summary>
public class AdminIssueReportQueryService(
    IssueReportDbContext context,
    ILogger<AdminIssueReportQueryService> logger) : IAdminIssueReportQueryService
{
    /// <inheritdoc />
    public async Task<Result<AdminIssueReportFilterOptionsDto>> GetFilterOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var modules = await context.SystemModules
                .AsNoTracking()
                .Where(m => !m.IsInvalid)
                .OrderBy(m => m.ModuleName)
                .Select(m => new SystemModuleFilterOptionDto
                {
                    Code = m.SystemModuleCode,
                    Name = m.ModuleName
                })
                .ToListAsync(cancellationToken);

            var reporters = await context.SysIssuereports
                .AsNoTracking()
                .Where(r => !r.IsInvalid)
                .Select(r => r.ReporterName)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync(cancellationToken);

            var statuses = await context.SysIssuereportStatuses
                .AsNoTracking()
                .Where(s => !s.IsInvalid)
                .ToListAsync(cancellationToken);

            var statusOptions = statuses
                .Select(s => new StatusFilterOptionDto
                {
                    Code = s.StatusCode,
                    Name = s.StatusName,
                    Order = IssueReportStatusCodeMapper.TryParse(s.StatusCode, out var code)
                        ? IssueStatusWorkflow.GetOrder(code)
                        : int.MaxValue
                })
                .OrderBy(s => s.Order)
                .ThenBy(s => s.Name)
                .ToList();

            return Result<AdminIssueReportFilterOptionsDto>.Success(new AdminIssueReportFilterOptionsDto
            {
                SystemModules = modules,
                Reporters = reporters,
                Statuses = statusOptions
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入後台篩選選項失敗");
            return Result<AdminIssueReportFilterOptionsDto>.Failure("載入篩選選項失敗", "IR-ADMIN-001");
        }
    }

    /// <inheritdoc />
    public async Task<Result<PaginatedList<AdminIssueReportListRowDto>>> QueryPagedAsync(
        AdminIssueReportFilter filter,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            pageSize = pageSize < 1 ? 10 : pageSize;

            var query = BuildFilteredQuery(filter);
            var rawItems = await query
                .Select(r => new
                {
                    r.Id,
                    r.ReportNumber,
                    ModuleName = r.SystemModule!.ModuleName,
                    r.ReporterName,
                    r.StatusCode,
                    StatusName = r.Status!.StatusName,
                    r.ReportAt,
                    r.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var ordered = rawItems
                .Select(r => new AdminIssueReportListRowDto
                {
                    Id = r.Id,
                    ReportNumber = r.ReportNumber ?? string.Empty,
                    SystemModuleName = r.ModuleName,
                    ReporterName = r.ReporterName,
                    StatusCode = r.StatusCode,
                    StatusName = r.StatusName,
                    ReportAt = r.ReportAt,
                    StatusOrder = IssueReportStatusCodeMapper.TryParse(r.StatusCode, out var code)
                        ? IssueStatusWorkflow.GetOrder(code)
                        : int.MaxValue
                })
                .OrderBy(r => r.StatusOrder)
                .ThenByDescending(r => r.ReportAt)
                .ToList();

            var count = ordered.Count;
            var pageItems = ordered
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Result<PaginatedList<AdminIssueReportListRowDto>>.Success(
                new PaginatedList<AdminIssueReportListRowDto>(pageItems, count, pageIndex, pageSize));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入後台清單失敗");
            return Result<PaginatedList<AdminIssueReportListRowDto>>.Failure("載入清單失敗", "IR-ADMIN-002");
        }
    }

    /// <inheritdoc />
    public async Task<Result<AdminEditIssueReportDto>> GetForEditAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await context.SysIssuereports
                .AsNoTracking()
                .Where(r => r.Id == id && !r.IsInvalid)
                .Include(r => r.Status)
                .Include(r => r.SystemModule)
                .Include(r => r.Feedbacks.Where(f => !f.IsInvalid))
                .FirstOrDefaultAsync(cancellationToken);

            if (entity is null)
            {
                return Result<AdminEditIssueReportDto>.NotFound("找不到回報資料");
            }

            var statusNames = await context.SysIssuereportStatuses
                .AsNoTracking()
                .Where(s => !s.IsInvalid)
                .ToDictionaryAsync(s => s.StatusCode, s => s.StatusName, cancellationToken);

            var currentStatus = IssueReportStatusCodeMapper.Parse(entity.StatusCode);
            var targetOptions = IssueStatusWorkflow.GetMaintenanceTargetOptions(currentStatus)
                .Select(code => new StatusFilterOptionDto
                {
                    Code = code.ToPersistedCode(),
                    Name = statusNames.GetValueOrDefault(code.ToPersistedCode(), code.ToPersistedCode()),
                    Order = IssueStatusWorkflow.GetOrder(code)
                })
                .ToList();

            var history = entity.Feedbacks
                .OrderBy(f => f.Seq ?? int.MaxValue)
                .Select(f => new FeedbackHistoryRowDto
                {
                    Seq = f.Seq ?? 0,
                    FromStatusName = f.FromStatusCode is null
                        ? null
                        : statusNames.GetValueOrDefault(f.FromStatusCode),
                    ToStatusName = statusNames.GetValueOrDefault(f.ToStatusCode, f.ToStatusCode),
                    FeedbackText = f.FeedbackText,
                    FeedbackAt = f.FeedbackAt,
                    HandlerName = IssueReportFeedbackDisplayHelper.GetHandlerDisplayName(f.FeedbackBy)
                })
                .ToList();

            return Result<AdminEditIssueReportDto>.Success(new AdminEditIssueReportDto
            {
                Id = entity.Id,
                ReportNumber = entity.ReportNumber ?? string.Empty,
                SystemModuleName = entity.SystemModule!.ModuleName,
                ReporterName = entity.ReporterName,
                IssueDescription = entity.IssueDescription,
                StatusCode = entity.StatusCode,
                StatusName = entity.Status!.StatusName,
                ReportAt = entity.ReportAt,
                IssueFeedback = entity.IssueFeedback,
                FeedbackAt = entity.FeedbackAt,
                FeedbackHistory = history,
                TargetStatusOptions = targetOptions
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入 Edit 頁失敗 Id={Id}", id);
            return Result<AdminEditIssueReportDto>.Failure("載入資料失敗", "IR-ADMIN-003");
        }
    }

    private IQueryable<SysIssuereport> BuildFilteredQuery(AdminIssueReportFilter filter)
    {
        var query = context.SysIssuereports
            .AsNoTracking()
            .Where(r => !r.IsInvalid)
            .Include(r => r.Status)
            .Include(r => r.SystemModule)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SystemModuleCode))
        {
            query = query.Where(r => r.SystemModuleCode == filter.SystemModuleCode);
        }

        if (!string.IsNullOrWhiteSpace(filter.ReporterName))
        {
            query = query.Where(r => r.ReporterName == filter.ReporterName);
        }

        if (!string.IsNullOrWhiteSpace(filter.StatusCode))
        {
            query = query.Where(r => r.StatusCode == filter.StatusCode);
        }

        return query;
    }
}
