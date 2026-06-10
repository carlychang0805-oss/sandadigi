// <spec-ref>F-003-問題處理流程</spec-ref>
// <last-sync>2026-06-10

using IssueReportEntities;
using IssueReportEntities.Entities;
using IssueReportSite.Enums;
using IssueReportSite.Helpers;
using IssueReportSite.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueReportSite.Services.Admin;

/// <summary>
/// 維運處理回覆更新服務。
/// </summary>
public class UpdateFeedbackService(
    IssueReportDbContext context,
    ILogger<UpdateFeedbackService> logger) : IUpdateFeedbackService
{
    /// <inheritdoc />
    public async Task<Result> SubmitAsync(
        AdminEditSubmitRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var entity = await context.SysIssuereports
                .FirstOrDefaultAsync(r => r.Id == request.Id && !r.IsInvalid, cancellationToken);

            if (entity is null)
            {
                return Result.Failure("找不到回報主檔", "IR-FEEDBACK-404");
            }

            if (!IssueReportStatusCodeMapper.TryParse(entity.StatusCode, out var fromStatus))
            {
                return Result.Failure("狀態資料異常", "IR-STATUS-TRANSITION-001");
            }

            if (!IssueReportStatusCodeMapper.TryParse(request.TargetStatusCode, out var toStatus))
            {
                return Result.Failure("請選擇有效的目標狀態", "IR-STATUS-TRANSITION-001");
            }

            var transitionValidation = IssueStatusWorkflow.ValidateMaintenanceTransition(fromStatus, toStatus);
            if (!transitionValidation.IsSuccess)
            {
                return transitionValidation;
            }

            var feedbackText = string.IsNullOrWhiteSpace(request.FeedbackText)
                ? null
                : request.FeedbackText.Trim();

            if (IssueStatusWorkflow.RequiresFeedbackOnTransition(fromStatus, toStatus)
                && string.IsNullOrWhiteSpace(feedbackText))
            {
                return Result.Failure("進入已完成（待確認）時，處理回覆為必填", "IR-FEEDBACK-001");
            }

            if (feedbackText?.Length > 2000)
            {
                return Result.Failure("處理回覆不可超過 2000 字", "IR-FEEDBACK-VALIDATION-001");
            }

            var now = DateTimeHelper.GetCurrentTime();
            var shouldAppendHistory = fromStatus != toStatus || !string.IsNullOrWhiteSpace(feedbackText);

            if (shouldAppendHistory)
            {
                context.SysIssuereportFeedbacks.Add(new SysIssuereportFeedback
                {
                    IssuereportId = entity.Id,
                    FromStatusCode = fromStatus.ToPersistedCode(),
                    ToStatusCode = toStatus.ToPersistedCode(),
                    FeedbackText = feedbackText,
                    FeedbackAt = now,
                    CreatedAt = now,
                    CreatedBy = actorUserId,
                    FeedbackBy = actorUserId,
                    IsInvalid = false
                });
            }

            entity.StatusCode = toStatus.ToPersistedCode();
            if (!string.IsNullOrWhiteSpace(feedbackText))
            {
                entity.IssueFeedback = feedbackText;
                entity.FeedbackAt = now;
            }

            entity.UpdatedAt = now;
            entity.UpdatedBy = actorUserId;

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success("提交成功");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "維運提交失敗 Id={Id}", request.Id);
            return Result.Failure("提交失敗，請稍後再試", "IR-FEEDBACK-500");
        }
    }
}
