using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventPhoto.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLogoPositionAndOpacity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "logo_opacity",
                table: "watermark_configurations",
                type: "real",
                nullable: false,
                defaultValue: 1f);

            migrationBuilder.AddColumn<string>(
                name: "logo_position",
                table: "watermark_configurations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "BottomRight");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "logo_opacity",
                table: "watermark_configurations");

            migrationBuilder.DropColumn(
                name: "logo_position",
                table: "watermark_configurations");
        }
    }
}
