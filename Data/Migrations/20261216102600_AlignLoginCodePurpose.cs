using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomRadar.Data.Migrations;

/// <inheritdoc />
public partial class _20261216102600_AlignLoginCodePurpose : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Purpose",
            table: "LoginCodes",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "signin");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Purpose",
            table: "LoginCodes");
    }
}
