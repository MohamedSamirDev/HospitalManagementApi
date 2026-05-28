using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class RenamrBed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bads_Rooms_RoomId",
                table: "Bads");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Bads",
                table: "Bads");

            migrationBuilder.RenameTable(
                name: "Bads",
                newName: "Beds");

            migrationBuilder.RenameIndex(
                name: "IX_Bads_RoomId",
                table: "Beds",
                newName: "IX_Beds_RoomId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Beds",
                table: "Beds",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Beds_Rooms_RoomId",
                table: "Beds",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Beds_Rooms_RoomId",
                table: "Beds");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Beds",
                table: "Beds");

            migrationBuilder.RenameTable(
                name: "Beds",
                newName: "Bads");

            migrationBuilder.RenameIndex(
                name: "IX_Beds_RoomId",
                table: "Bads",
                newName: "IX_Bads_RoomId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Bads",
                table: "Bads",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bads_Rooms_RoomId",
                table: "Bads",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
