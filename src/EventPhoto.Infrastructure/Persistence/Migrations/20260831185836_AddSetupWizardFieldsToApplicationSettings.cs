using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventPhoto.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSetupWizardFieldsToApplicationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cache_storage_path",
                table: "application_settings",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_password_changed",
                table: "application_settings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_setup_complete",
                table: "application_settings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "photo_storage_path",
                table: "application_settings",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "setup_completed_at",
                table: "application_settings",
                type: "timestamp with time zone",
                nullable: true);

            // ── Safety guard for existing installations ───────────────────────────
            // Any row where studio_name is non-empty and not the seeded default is
            // already configured. Mark it complete so the wizard does not intercept
            // studio owners who are already using the platform.
            migrationBuilder.Sql(@"
                UPDATE application_settings
                SET    is_setup_complete   = TRUE,
                       is_password_changed = TRUE,
                       setup_completed_at  = NOW()
                WHERE  studio_name IS NOT NULL
                AND    studio_name <> ''
                AND    studio_name <> 'My Photography Studio';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cache_storage_path",
                table: "application_settings");

            migrationBuilder.DropColumn(
                name: "is_password_changed",
                table: "application_settings");

            migrationBuilder.DropColumn(
                name: "is_setup_complete",
                table: "application_settings");

            migrationBuilder.DropColumn(
                name: "photo_storage_path",
                table: "application_settings");

            migrationBuilder.DropColumn(
                name: "setup_completed_at",
                table: "application_settings");
        }
    }
}
