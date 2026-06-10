using IssueReportSite.Enums;
using IssueReportSite.Models;

namespace IssueReportSite.Helpers;

/// <summary>
/// 問題回報狀態 Workflow 驗證與排序輔助。
/// </summary>
public static class IssueStatusWorkflow
{
    /// <summary>
    /// 取得清單排序順序。
    /// </summary>
    /// <param name="status">狀態。</param>
    /// <returns>排序值。</returns>
    public static int GetOrder(IssueReportStatusCode status) => status switch
    {
        IssueReportStatusCode.Backlog => 0,
        IssueReportStatusCode.Pending => 1,
        IssueReportStatusCode.InProgress => 2,
        IssueReportStatusCode.Done => 3,
        IssueReportStatusCode.UserConfirmed => 4,
        IssueReportStatusCode.ConfirmRejected => 4,
        IssueReportStatusCode.Closed => 5,
        _ => int.MaxValue
    };

    /// <summary>
    /// 是否為待使用者確認狀態。
    /// </summary>
    /// <param name="status">狀態。</param>
    /// <returns>是否為 done。</returns>
    public static bool IsAwaitingUserConfirm(IssueReportStatusCode status) =>
        status == IssueReportStatusCode.Done;

    /// <summary>
    /// 是否為使用者已確認。
    /// </summary>
    /// <param name="status">狀態。</param>
    /// <returns>是否為 user_confirmed。</returns>
    public static bool IsUserConfirmed(IssueReportStatusCode status) =>
        status == IssueReportStatusCode.UserConfirmed;

    /// <summary>
    /// 是否為確認未通過。
    /// </summary>
    /// <param name="status">狀態。</param>
    /// <returns>是否為 confirm_rejected。</returns>
    public static bool IsConfirmRejected(IssueReportStatusCode status) =>
        status == IssueReportStatusCode.ConfirmRejected;

    /// <summary>
    /// 是否已結案。
    /// </summary>
    /// <param name="status">狀態。</param>
    /// <returns>是否為 closed。</returns>
    public static bool IsClosed(IssueReportStatusCode status) =>
        status == IssueReportStatusCode.Closed;

    /// <summary>
    /// 判定進入 done 時回覆是否必填。
    /// </summary>
    /// <param name="from">目前狀態。</param>
    /// <param name="to">目標狀態。</param>
    /// <returns>是否必填回覆。</returns>
    public static bool RequiresFeedbackOnTransition(IssueReportStatusCode from, IssueReportStatusCode to) =>
        to == IssueReportStatusCode.Done && from != IssueReportStatusCode.Done;

    /// <summary>
    /// 維運路徑轉換驗證。
    /// </summary>
    /// <param name="from">目前狀態。</param>
    /// <param name="to">目標狀態。</param>
    /// <returns>驗證結果。</returns>
    public static Result ValidateMaintenanceTransition(IssueReportStatusCode from, IssueReportStatusCode to)
    {
        if (from == IssueReportStatusCode.Closed)
        {
            return Result.Failure("已結案案件不可再變更狀態", "IR-STATUS-TRANSITION-001");
        }

        if (to is IssueReportStatusCode.UserConfirmed or IssueReportStatusCode.ConfirmRejected)
        {
            return Result.Failure("維運不可直接設定使用者確認狀態", "IR-STATUS-TRANSITION-001");
        }

        if (from == IssueReportStatusCode.ConfirmRejected && to == IssueReportStatusCode.Closed)
        {
            return Result.Failure("確認未通過的案件不可直接結案", "IR-STATUS-CLOSE-001");
        }

        if (from == IssueReportStatusCode.ConfirmRejected && to == IssueReportStatusCode.Pending)
        {
            return Result.Failure("確認未通過的案件不可改回待處理", "IR-STATUS-TRANSITION-001");
        }

        if (from == to)
        {
            return Result.Success();
        }

        var allowed = (from, to) switch
        {
            (IssueReportStatusCode.Backlog, IssueReportStatusCode.Pending) => true,
            (IssueReportStatusCode.Pending, IssueReportStatusCode.InProgress) => true,
            (IssueReportStatusCode.InProgress, IssueReportStatusCode.Done) => true,
            (IssueReportStatusCode.Done, IssueReportStatusCode.InProgress) => true,
            (IssueReportStatusCode.Done, IssueReportStatusCode.Closed) => true,
            (IssueReportStatusCode.UserConfirmed, IssueReportStatusCode.Closed) => true,
            (IssueReportStatusCode.ConfirmRejected, IssueReportStatusCode.InProgress) => true,
            (IssueReportStatusCode.ConfirmRejected, IssueReportStatusCode.Done) => true,
            _ => false
        };

        return allowed
            ? Result.Success()
            : Result.Failure("不允許的狀態轉換", "IR-STATUS-TRANSITION-001");
    }

    /// <summary>
    /// 回報者路徑轉換驗證（done → user_confirmed | confirm_rejected）。
    /// </summary>
    /// <param name="from">目前狀態。</param>
    /// <param name="to">目標狀態。</param>
    /// <returns>驗證結果。</returns>
    public static Result ValidateReporterConfirmTransition(IssueReportStatusCode from, IssueReportStatusCode to)
    {
        if (from != IssueReportStatusCode.Done)
        {
            return Result.Failure("僅已完成（待確認）狀態可進行使用者確認", "IR-CONFIRM-001");
        }

        if (to is IssueReportStatusCode.UserConfirmed or IssueReportStatusCode.ConfirmRejected)
        {
            return Result.Success();
        }

        return Result.Failure("不允許的確認轉換", "IR-STATUS-TRANSITION-001");
    }

    /// <summary>
    /// 取得 Admin/Edit 可選目標狀態。
    /// </summary>
    /// <param name="current">目前狀態。</param>
    /// <returns>可選狀態清單。</returns>
    public static IReadOnlyList<IssueReportStatusCode> GetMaintenanceTargetOptions(IssueReportStatusCode current)
    {
        if (current == IssueReportStatusCode.Closed)
        {
            return [];
        }

        var candidates = new List<IssueReportStatusCode> { current };

        foreach (IssueReportStatusCode target in Enum.GetValues<IssueReportStatusCode>())
        {
            if (target == current)
            {
                continue;
            }

            if (ValidateMaintenanceTransition(current, target).IsSuccess)
            {
                candidates.Add(target);
            }
        }

        return candidates
            .Distinct()
            .OrderBy(GetOrder)
            .ToList();
    }
}
