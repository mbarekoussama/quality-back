using back.Application.Common.Interfaces;
using back.Domain.Entities;
using back.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace back.Api.Endpoints;

public static class PlatformSettingsEndpoints
{
    public static IEndpointRouteBuilder MapPlatformSettings(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/platform-settings")
            .WithTags("Platform Settings")
            .RequireAuthorization();

        g.MapGet("/", async (IApplicationDbContext db) =>
        {
            var settings = await GetOrCreateAsync(db);
            return Results.Ok(ToDto(settings));
        })
        .WithSummary("Obtenir les paramètres de la plateforme");

        g.MapPut("/", async (
            UpdatePlatformSettingsRequest body,
            IApplicationDbContext db,
            ICurrentUserService currentUser) =>
        {
            var admin = await RequireAdminAsync(db, currentUser);
            if (admin is null)
            {
                return Results.Forbid();
            }

            var settings = await GetOrCreateAsync(db);

            settings.PlatformName = body.PlatformName.Trim();
            settings.PlatformDescription = Normalize(body.PlatformDescription);
            settings.DefaultLanguage = body.DefaultLanguage.Trim().ToLowerInvariant();
            settings.Timezone = body.Timezone.Trim();
            settings.EnableEmailNotifications = body.EnableEmailNotifications;
            settings.EnableInAppNotifications = body.EnableInAppNotifications;
            settings.EnableMaintenanceMode = body.EnableMaintenanceMode;
            settings.DashboardDefaultPeriod = NormalizePeriod(body.DashboardDefaultPeriod);
            settings.DashboardRefreshIntervalSeconds = Math.Clamp(body.DashboardRefreshIntervalSeconds, 10, 3600);
            settings.DashboardShowKpis = body.DashboardShowKpis;
            settings.DashboardShowRecentActivities = body.DashboardShowRecentActivities;
            settings.DashboardShowNotificationsWidget = body.DashboardShowNotificationsWidget;
            settings.SupportEmail = Normalize(body.SupportEmail);
            settings.SupportPhone = Normalize(body.SupportPhone);
            settings.WebsiteUrl = Normalize(body.WebsiteUrl);
            settings.LogoUrl = Normalize(body.LogoUrl);
            settings.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            return Results.Ok(new
            {
                message = "Paramètres plateforme mis à jour.",
                settings = ToDto(settings)
            });
        })
        .WithSummary("Mettre à jour les paramètres de la plateforme (Admin)");

        return app;
    }

    private static async Task<PlatformSettings> GetOrCreateAsync(IApplicationDbContext db)
    {
        var settings = await db.PlatformSettings
            .OrderBy(s => s.UpdatedAt)
            .FirstOrDefaultAsync();

        if (settings is not null)
        {
            return settings;
        }

        settings = new PlatformSettings
        {
            UpdatedAt = DateTime.UtcNow
        };

        db.PlatformSettings.Add(settings);
        await db.SaveChangesAsync();

        return settings;
    }

    private static async Task<Utilisateur?> RequireAdminAsync(
        IApplicationDbContext db,
        ICurrentUserService currentUser)
    {
        if (string.IsNullOrWhiteSpace(currentUser.Email)) return null;

        var me = await db.Utilisateurs.FirstOrDefaultAsync(
            u => u.Email == currentUser.Email && u.Actif);

        return me is not null && me.RoleGlobal == RoleGlobal.ADMIN_ORG
            ? me
            : null;
    }

    private static object ToDto(PlatformSettings settings) => new
    {
        id = settings.Id,
        platformName = settings.PlatformName,
        platformDescription = settings.PlatformDescription,
        defaultLanguage = settings.DefaultLanguage,
        timezone = settings.Timezone,
        enableEmailNotifications = settings.EnableEmailNotifications,
        enableInAppNotifications = settings.EnableInAppNotifications,
        enableMaintenanceMode = settings.EnableMaintenanceMode,
        dashboardDefaultPeriod = settings.DashboardDefaultPeriod,
        dashboardRefreshIntervalSeconds = settings.DashboardRefreshIntervalSeconds,
        dashboardShowKpis = settings.DashboardShowKpis,
        dashboardShowRecentActivities = settings.DashboardShowRecentActivities,
        dashboardShowNotificationsWidget = settings.DashboardShowNotificationsWidget,
        supportEmail = settings.SupportEmail,
        supportPhone = settings.SupportPhone,
        websiteUrl = settings.WebsiteUrl,
        logoUrl = settings.LogoUrl,
        updatedAt = settings.UpdatedAt
    };

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value)
        ? null
        : value.Trim();

    private static string NormalizePeriod(string? value)
    {
        var normalized = string.IsNullOrWhiteSpace(value)
            ? "month"
            : value.Trim().ToLowerInvariant();

        return normalized is "day" or "week" or "month" or "quarter" or "year"
            ? normalized
            : "month";
    }

    private sealed record UpdatePlatformSettingsRequest(
        string PlatformName,
        string? PlatformDescription,
        string DefaultLanguage,
        string Timezone,
        bool EnableEmailNotifications,
        bool EnableInAppNotifications,
        bool EnableMaintenanceMode,
        string DashboardDefaultPeriod,
        int DashboardRefreshIntervalSeconds,
        bool DashboardShowKpis,
        bool DashboardShowRecentActivities,
        bool DashboardShowNotificationsWidget,
        string? SupportEmail,
        string? SupportPhone,
        string? WebsiteUrl,
        string? LogoUrl);
}
