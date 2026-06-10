// <spec-ref>F-001-問題回報前台</spec-ref>
// <last-sync>2026-06-10

using IssueReportEntities;
using IssueReportSite.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueReportSite.Services.IssueReport;

/// <summary>
/// 系統模組查詢服務。
/// </summary>
public class SystemModuleLookupService(
    IssueReportDbContext context,
    ILogger<SystemModuleLookupService> logger) : ISystemModuleLookupService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<SystemModuleOptionDto>>> GetActiveModulesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await context.SystemModules
                .AsNoTracking()
                .Where(m => !m.IsInvalid)
                .OrderBy(m => m.ModuleName)
                .Select(m => new SystemModuleOptionDto
                {
                    Code = m.SystemModuleCode,
                    Name = m.ModuleName
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<SystemModuleOptionDto>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "載入系統模組選項失敗");
            return Result<IReadOnlyList<SystemModuleOptionDto>>.Failure("載入系統選項失敗", "IR-MODULE-001");
        }
    }
}
