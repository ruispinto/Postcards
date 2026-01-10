using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Postcards.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddTableCardIdent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CardIdents",
                columns: table => new
                {
                    IdentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescFrtIdent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescBckIdent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CardOrigId = table.Column<int>(type: "int", nullable: true),
                    CardIdentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardIdents", x => x.IdentId);
                    table.ForeignKey(
                        name: "FK_CardIdents_Cards_CardIdentId",
                        column: x => x.CardIdentId,
                        principalTable: "Cards",
                        principalColumn: "CardId");
                    table.ForeignKey(
                        name: "FK_CardIdents_Cards_CardOrigId",
                        column: x => x.CardOrigId,
                        principalTable: "Cards",
                        principalColumn: "CardId");
                });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CardIdents");

        }
    }
}
