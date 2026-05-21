using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Heimdall.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddIsOpen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "isCritical",
                table: "ScanPorts",
                newName: "IsCritical");

            migrationBuilder.AddColumn<bool>(
                name: "IsOpen",
                table: "ScanResults",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOpen",
                table: "ScanResults");

            migrationBuilder.RenameColumn(
                name: "IsCritical",
                table: "ScanPorts",
                newName: "isCritical");
        }
    }
}
