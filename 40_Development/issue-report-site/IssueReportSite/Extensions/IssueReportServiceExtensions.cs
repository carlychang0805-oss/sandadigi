using IssueReportSite.Services.Admin;
using IssueReportSite.Services.IssueReport;

namespace IssueReportSite.Extensions;

/// <summary>
/// IssueReport 服務 DI 擴充。
/// </summary>
public static class IssueReportServiceExtensions
{
    /// <summary>
    /// 註冊 IssueReport 站台服務。
    /// </summary>
    /// <param name="services">服務集合。</param>
    /// <returns>服務集合。</returns>
    public static IServiceCollection AddIssueReportServices(this IServiceCollection services)
    {
        services.AddScoped<IIssueReportCreateService, IssueReportCreateService>();
        services.AddScoped<IIssueReportStatusQueryService, IssueReportStatusQueryService>();
        services.AddScoped<ISystemModuleLookupService, SystemModuleLookupService>();
        services.AddScoped<IIssueReportUserConfirmService, IssueReportUserConfirmService>();
        services.AddScoped<IAdminIssueReportQueryService, AdminIssueReportQueryService>();
        services.AddScoped<IUpdateFeedbackService, UpdateFeedbackService>();
        return services;
    }
}
