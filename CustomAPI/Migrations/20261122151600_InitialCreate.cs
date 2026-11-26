using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomAPI.Migrations;

/// <inheritdoc />
public partial class _20261122151600_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Vehicles",
            columns: table => new
            {
                ModelNumber = table.Column<int>(type: "INTEGER", nullable: false),
                Brand = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Price = table.Column<decimal>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vehicles", x => x.ModelNumber);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Vehicles");
    }
}
