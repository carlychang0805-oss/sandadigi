using IssueReportEntities;
using IssueReportSite.Extensions;
using Microsoft.EntityFrameworkCore;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("ISSUEREPORT_CONNECTION_STRING")
    ?? Environment.GetEnvironmentVariable("ISSUE_REPORT_DB_CONNECTION");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "請設定 ConnectionStrings:DefaultConnection 或環境變數 ISSUEREPORT_CONNECTION_STRING");
}

builder.Services.AddDbContext<IssueReportDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIssueReportServices();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
