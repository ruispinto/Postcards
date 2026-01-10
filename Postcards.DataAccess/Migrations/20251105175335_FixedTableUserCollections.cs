using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Postcards.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixedTableUserCollections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TansactValue",
                table: "UserCollections",
                newName: "TransactValue");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TransactValue",
                table: "UserCollections",
                newName: "TansactValue");
        }
    }
}
