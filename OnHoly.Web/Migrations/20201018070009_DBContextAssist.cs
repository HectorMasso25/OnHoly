using Microsoft.EntityFrameworkCore.Migrations;

namespace OnHoly.Web.Migrations
{
    public partial class DBContextAssist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assistance_Meetings_MeetingId",
                table: "Assistance");

            migrationBuilder.DropForeignKey(
                name: "FK_Assistance_AspNetUsers_UserId",
                table: "Assistance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Assistance",
                table: "Assistance");

            migrationBuilder.RenameTable(
                name: "Assistance",
                newName: "Assistances");

            migrationBuilder.RenameIndex(
                name: "IX_Assistance_UserId",
                table: "Assistances",
                newName: "IX_Assistances_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Assistance_MeetingId",
                table: "Assistances",
                newName: "IX_Assistances_MeetingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assistances",
                table: "Assistances",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Assistances_Id",
                table: "Assistances",
                column: "Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assistances_Meetings_MeetingId",
                table: "Assistances",
                column: "MeetingId",
                principalTable: "Meetings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assistances_AspNetUsers_UserId",
                table: "Assistances",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assistances_Meetings_MeetingId",
                table: "Assistances");

            migrationBuilder.DropForeignKey(
                name: "FK_Assistances_AspNetUsers_UserId",
                table: "Assistances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Assistances",
                table: "Assistances");

            migrationBuilder.DropIndex(
                name: "IX_Assistances_Id",
                table: "Assistances");

            migrationBuilder.RenameTable(
                name: "Assistances",
                newName: "Assistance");

            migrationBuilder.RenameIndex(
                name: "IX_Assistances_UserId",
                table: "Assistance",
                newName: "IX_Assistance_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Assistances_MeetingId",
                table: "Assistance",
                newName: "IX_Assistance_MeetingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assistance",
                table: "Assistance",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assistance_Meetings_MeetingId",
                table: "Assistance",
                column: "MeetingId",
                principalTable: "Meetings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assistance_AspNetUsers_UserId",
                table: "Assistance",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
