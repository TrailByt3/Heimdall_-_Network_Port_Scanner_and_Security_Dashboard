using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Heimdall.Server.Migrations
{
    /// <inheritdoc />
    public partial class FixScanResultsColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "ScanTargets",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ScanTargets",
                newName: "Comment");
        }
    }
}
