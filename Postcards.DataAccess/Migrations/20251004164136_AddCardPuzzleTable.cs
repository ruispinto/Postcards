using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Postcards.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCardPuzzleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CardPuzzles",
                columns: table => new
                {
                    PuzzleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PuzzleCardId = table.Column<int>(type: "int", nullable: false),
                    PuzzleNumber = table.Column<int>(type: "int", nullable: false),
                    ShwFrtImg = table.Column<bool>(type: "bit", nullable: false),
                    FrontImg = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ShwBckImg = table.Column<bool>(type: "bit", nullable: false),
                    BackImg = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PuzzleDesc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardPuzzles", x => x.PuzzleId);
                    table.ForeignKey(
                        name: "FK_CardPuzzles_Cards_PuzzleCardId",
                        column: x => x.PuzzleCardId,
                        principalTable: "Cards",
                        principalColumn: "CardId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CardPuzzles_PuzzleCardId",
                table: "CardPuzzles",
                column: "PuzzleCardId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CardPuzzles");
        }
    }
}
