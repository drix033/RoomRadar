using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomRadar.Data.Migrations;

/// <inheritdoc />
public partial class _20261127132338_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Rooms",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Floor = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                MaintenanceStatus = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rooms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Schedules",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                Subject = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Professor = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                YearSection = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                DayOfWeek = table.Column<int>(type: "INTEGER", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                EndTime = table.Column<TimeOnly>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Schedules", x => x.Id);
                table.ForeignKey(
                    name: "FK_Schedules_Rooms_RoomId",
                    column: x => x.RoomId,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_Code",
            table: "Rooms",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Schedules_RoomId_DayOfWeek",
            table: "Schedules",
            columns: new[] { "RoomId", "DayOfWeek" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Schedules");

        migrationBuilder.DropTable(
            name: "Rooms");
    }
}
