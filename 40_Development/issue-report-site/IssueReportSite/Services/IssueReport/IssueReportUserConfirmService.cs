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
/// 使用者確認服務。
/// </summary>
public class IssueReportUserConfirmService(
    IssueReportDbContext context,
    ILogger<IssueReportUserConfirmService> logger) : IIssueReportUserConfirmService
{
    /// <inheritdoc />
    public Task<Result> ConfirmFixedAsync(
        Guid issuereportId,
        Guid actorUserId,
        string? confirmationFeedback = null,
        CancellationToken cancellationToken = default) =>
        ConfirmAsync(
            issuereportId,
            IssueReportStatusCode.UserConfirmed,
            actorUserId,
            confirmationFeedback,
            cancellationToken);

    /// <inheritdoc />
    public Task<Result> ConfirmNotFixedAsync(
        Guid issuereportId,
        Guid actorUserId,
        string? confirmationFeedback = null,
        CancellationToken cancellationToken = default) =>
        ConfirmAsync(
            issuereportId,
            IssueReportStatusCode.ConfirmRejected,
            actorUserId,
            confirmationFeedback,
            cancellationToken);

    private async Task<Result> ConfirmAsync(
        Guid issuereportId,
        IssueReportStatusCode targetStatus,
        Guid actorUserId,
        string? confirmationFeedback,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var entity = await context.SysIssuereports
                .FirstOrDefaultAsync(r => r.Id == issuereportId && !r.IsInvalid, cancellationToken);

            if (entity is null)
            {
                return Result.Failure("找不到回報資料", "IR-FEEDBACK-404");
            }

            if (!IssueReportStatusCodeMapper.TryParse(entity.StatusCode, out var currentStatus))
            {
                return Result.Failure("狀態資料異常", "IR-CONFIRM-001");
            }

            if (currentStatus is IssueReportStatusCode.UserConfirmed or IssueReportStatusCode.ConfirmRejected)
            {
                return Result.Failure("此案件已確認過，不可重複操作", "IR-CONFIRM-002");
            }

            var validation = IssueStatusWorkflow.ValidateReporterConfirmTransition(currentStatus, targetStatus);
            if (!validation.IsSuccess)
            {
                return validation;
            }

            var feedbackText = string.IsNullOrWhiteSpace(confirmationFeedback)
                ? null
                : confirmationFeedback.Trim();

            if (feedbackText?.Length > 2000)
            {
                return Result.Failure("確認說明不可超過 2000 字", "IR-CONFIRM-VALIDATION-001");
            }

            var now = DateTimeHelper.GetCurrentTime();
            var fromStatusCode = currentStatus.ToPersistedCode();
            var toStatusCode = targetStatus.ToPersistedCode();

            entity.StatusCode = toStatusCode;
            entity.UserConfirmationAt = now;
            entity.UpdatedAt = now;
            entity.UpdatedBy = actorUserId;

            if (feedbackText is not null)
            {
                context.SysIssuereportFeedbacks.Add(new SysIssuereportFeedback
                {
                    IssuereportId = entity.Id,
                    FromStatusCode = fromStatusCode,
                    ToStatusCode = toStatusCode,
                    FeedbackText = feedbackText,
                    FeedbackAt = now,
                    CreatedAt = now,
                    CreatedBy = actorUserId,
                    FeedbackBy = actorUserId,
                    IsInvalid = false
                });
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success("確認成功");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "使用者確認失敗 Id={Id}", issuereportId);
            return Result.Failure("確認失敗，請稍後再試", "IR-CONFIRM-500");
        }
    }
}
