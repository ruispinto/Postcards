using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Postcards.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddTableUserCollections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserCollections",
                columns: table => new
                {
                    ColId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserCollectorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UserCardId = table.Column<int>(type: "int", nullable: false),
                    UserChoosing = table.Column<int>(type: "int", nullable: false),
                    QtyOwned = table.Column<int>(type: "int", nullable: false),
                    IsFav = table.Column<bool>(type: "bit", nullable: false),
                    TransactDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TransactType = table.Column<int>(type: "int", nullable: false),
                    TansactValue = table.Column<double>(type: "float", nullable: false),
                    TransactPlace = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserCountryId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCollections", x => x.ColId);
                    table.ForeignKey(
                        name: "FK_UserCollections_AspNetUsers_UserCollectorId",
                        column: x => x.UserCollectorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserCollections_Cards_UserCardId",
                        column: x => x.UserCardId,
                        principalTable: "Cards",
                        principalColumn: "CardId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserCollections_Countries_UserCountryId",
                        column: x => x.UserCountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserCollections_UserCardId",
                table: "UserCollections",
                column: "UserCardId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCollections_UserCollectorId",
                table: "UserCollections",
                column: "UserCollectorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCollections_UserCountryId",
                table: "UserCollections",
                column: "UserCountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserCollections");
        }
    }
}
