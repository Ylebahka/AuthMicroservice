using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFirstApi.Migrations
{
    /// <inheritdoc />
    public partial class RemovedShopDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Shops");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Shops",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Adress = table.Column<string>(type: "TEXT", nullable: false),
                    FirstKeyHolderId = table.Column<int>(type: "INTEGER", nullable: false),
                    FirstKeyHolderName = table.Column<string>(type: "TEXT", nullable: false),
                    SecondKeyHolderId = table.Column<int>(type: "INTEGER", nullable: false),
                    SecondKeyHolderName = table.Column<string>(type: "TEXT", nullable: false),
                    ThirdKeyHolderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ThirdKeyHolderName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shops", x => x.id);
                });
        }
    }
}
