using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace back.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDashboardSettingsToPlatformSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DashboardDefaultPeriod",
                table: "PlatformSettings",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "month");

            migrationBuilder.AddColumn<int>(
                name: "DashboardRefreshIntervalSeconds",
                table: "PlatformSettings",
                type: "integer",
                nullable: false,
                defaultValue: 60);

            migrationBuilder.AddColumn<bool>(
                name: "DashboardShowKpis",
                table: "PlatformSettings",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "DashboardShowNotificationsWidget",
                table: "PlatformSettings",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "DashboardShowRecentActivities",
                table: "PlatformSettings",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DashboardDefaultPeriod",
                table: "PlatformSettings");

            migrationBuilder.DropColumn(
                name: "DashboardRefreshIntervalSeconds",
                table: "PlatformSettings");

            migrationBuilder.DropColumn(
                name: "DashboardShowKpis",
                table: "PlatformSettings");

            migrationBuilder.DropColumn(
                name: "DashboardShowNotificationsWidget",
                table: "PlatformSettings");

            migrationBuilder.DropColumn(
                name: "DashboardShowRecentActivities",
                table: "PlatformSettings");
        }
    }
}
