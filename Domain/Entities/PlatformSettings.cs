namespace back.Domain.Entities;

public class PlatformSettings
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string PlatformName { get; set; } = "QualiFlow";
    public string? PlatformDescription { get; set; }
    public string DefaultLanguage { get; set; } = "fr";
    public string Timezone { get; set; } = "Africa/Casablanca";
    public bool EnableEmailNotifications { get; set; } = true;
    public bool EnableInAppNotifications { get; set; } = true;
    public bool EnableMaintenanceMode { get; set; }
    public string DashboardDefaultPeriod { get; set; } = "month";
    public int DashboardRefreshIntervalSeconds { get; set; } = 60;
    public bool DashboardShowKpis { get; set; } = true;
    public bool DashboardShowRecentActivities { get; set; } = true;
    public bool DashboardShowNotificationsWidget { get; set; } = true;
    public string? SupportEmail { get; set; }
    public string? SupportPhone { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? LogoUrl { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
