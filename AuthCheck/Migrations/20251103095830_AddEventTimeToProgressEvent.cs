using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Migrations
{
    /// <inheritdoc />
    public partial class AddEventTimeToProgressEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgress_Courses_CourseId",
                table: "CourseProgress");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgress_Modules_CurrentModuleId",
                table: "CourseProgress");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgress_Users_UserId",
                table: "CourseProgress");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseProgress",
                table: "CourseProgress");

            migrationBuilder.RenameTable(
                name: "CourseProgress",
                newName: "CourseProgresses");

            migrationBuilder.RenameIndex(
                name: "IX_CourseProgress_UserId",
                table: "CourseProgresses",
                newName: "IX_CourseProgresses_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseProgress_CurrentModuleId",
                table: "CourseProgresses",
                newName: "IX_CourseProgresses_CurrentModuleId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseProgress_CourseId",
                table: "CourseProgresses",
                newName: "IX_CourseProgresses_CourseId");

            migrationBuilder.AddColumn<DateTime>(
                name: "EventTime",
                table: "ProgressEvents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseProgresses",
                table: "CourseProgresses",
                column: "CourseProgressId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgresses_Courses_CourseId",
                table: "CourseProgresses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgresses_Modules_CurrentModuleId",
                table: "CourseProgresses",
                column: "CurrentModuleId",
                principalTable: "Modules",
                principalColumn: "ModuleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgresses_Users_UserId",
                table: "CourseProgresses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgresses_Courses_CourseId",
                table: "CourseProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgresses_Modules_CurrentModuleId",
                table: "CourseProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgresses_Users_UserId",
                table: "CourseProgresses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseProgresses",
                table: "CourseProgresses");

            migrationBuilder.DropColumn(
                name: "EventTime",
                table: "ProgressEvents");

            migrationBuilder.RenameTable(
                name: "CourseProgresses",
                newName: "CourseProgress");

            migrationBuilder.RenameIndex(
                name: "IX_CourseProgresses_UserId",
                table: "CourseProgress",
                newName: "IX_CourseProgress_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseProgresses_CurrentModuleId",
                table: "CourseProgress",
                newName: "IX_CourseProgress_CurrentModuleId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseProgresses_CourseId",
                table: "CourseProgress",
                newName: "IX_CourseProgress_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseProgress",
                table: "CourseProgress",
                column: "CourseProgressId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgress_Courses_CourseId",
                table: "CourseProgress",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgress_Modules_CurrentModuleId",
                table: "CourseProgress",
                column: "CurrentModuleId",
                principalTable: "Modules",
                principalColumn: "ModuleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgress_Users_UserId",
                table: "CourseProgress",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
