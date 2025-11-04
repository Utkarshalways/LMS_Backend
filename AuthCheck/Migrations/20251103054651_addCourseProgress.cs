using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Migrations
{
    /// <inheritdoc />
    public partial class addCourseProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceType",
                table: "ProgressEvents");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "ProgressEvents",
                newName: "EventType");

            migrationBuilder.CreateTable(
                name: "CourseProgress",
                columns: table => new
                {
                    CourseProgressId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CurrentModuleId = table.Column<long>(type: "bigint", nullable: true),
                    LastProgressTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PercentComplete = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseProgress", x => x.CourseProgressId);
                    table.ForeignKey(
                        name: "FK_CourseProgress_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseProgress_Modules_CurrentModuleId",
                        column: x => x.CurrentModuleId,
                        principalTable: "Modules",
                        principalColumn: "ModuleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseProgress_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgress_CourseId",
                table: "CourseProgress",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgress_CurrentModuleId",
                table: "CourseProgress",
                column: "CurrentModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgress_UserId",
                table: "CourseProgress",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseProgress");

            migrationBuilder.RenameColumn(
                name: "EventType",
                table: "ProgressEvents",
                newName: "Type");

            migrationBuilder.AddColumn<string>(
                name: "DeviceType",
                table: "ProgressEvents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
