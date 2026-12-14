using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RoomRadar.Data;

#nullable disable

namespace RoomRadar.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261214121500_AddCourseCode")]
public partial class AddCourseCode : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CourseCode",
            table: "Schedules",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE Schedules SET CourseCode = 'COMP-011' WHERE Subject = 'Introduction to Computing' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-012' WHERE Subject = 'Computer Programming 1' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-013' WHERE Subject = 'Data Structures' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-014' WHERE Subject = 'Discrete Structures' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-015' WHERE Subject = 'Discrete Mathematics' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-016' WHERE Subject = 'Database Systems' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-017' WHERE Subject = 'Algorithms' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-018' WHERE Subject = 'Web Development' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-019' WHERE Subject = 'Operating Systems' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-020' WHERE Subject = 'Information Assurance' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-021' WHERE Subject = 'Capstone Project 2' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-022' WHERE Subject = 'Software Engineering' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-023' WHERE Subject = 'Web Systems and Technologies' AND CourseCode IS NULL;
            UPDATE Schedules SET CourseCode = 'COMP-024' WHERE Subject = 'Web Development (Makeup)' AND CourseCode IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CourseCode",
            table: "Schedules");
    }
}
