using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoldTwice.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261129183343_AddOrganizerSiretUniqueIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Organizers_Siret",
            table: "Organizers",
            column: "Siret",
            unique: true,
            filter: "[Siret] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Organizers_Siret",
            table: "Organizers");
    }
}
